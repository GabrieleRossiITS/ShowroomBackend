using Dapper;
using Microsoft.AspNetCore.RateLimiting;
using PW.WebApi.Endpoints;
using PW.WebApi.Handlers;
using PW.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

//registrazione del type handler per gestire la serializzazione e deserializzazione di JsonDocument con Dapper
SqlMapper.AddTypeHandler(new JsonDocumentTypeHandler());

//configurazione CORS per permettere solo al frontend in localhost:3000 di accedere alle API
builder.Services.AddCors(options =>
{
    options.AddPolicy("OnlyFrontEnd", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

//regola di rate limiting per limitare le richieste a 100 al minuto per ogni client
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("BaseRule", limiterOptions =>
    {
        limiterOptions.PermitLimit = 100;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.QueueLimit = 0;
    });
    options.RejectionStatusCode = 429;
});

builder.Services.AddOpenApi();

// Configurazione del logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
if (builder.Environment.IsDevelopment())
{
    builder.Logging.AddDebug();
}

builder.Services.AddScoped<IArtworksServices, ArtworksServices>();
builder.Services.AddScoped<IExhibitionsServices, ExhibitionsServices>();
builder.Services.AddScoped<ISouvenirsServices, SouvenirsServices>();
builder.Services.AddScoped<IUsersServices, UsersServices>();

var app = builder.Build();

//abilitazione CORS e rate limiting
app.UseCors("OnlyFrontEnd");
app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "PW v1");
    });
}

// per permettere l'accesso alle immagini statiche in wwwroot/images
app.UseStaticFiles();
app.UseHttpsRedirection();

// politica di riconoscimento dell'API key per le richieste che iniziano con /api
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        var expectedKey = builder.Configuration.GetValue<string>("FrontendApiKey");
        var providedKey = context.Request.Headers["X-API-KEY"].FirstOrDefault();

        if (providedKey != expectedKey)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Accesso Negato");
            return;
        }
    }

    await next(context);
});

//ENDPOINTS 
app.MapArtworksEndpoints();
app.MapExhibitionsEndpoints();
app.MapSouvenirsEndpoints();
app.MapUsersEndpoints();

app.Run();