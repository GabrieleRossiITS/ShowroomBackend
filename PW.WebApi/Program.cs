using PW.WebApi.Endpoints;
using PW.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("OnlyFrontEnd", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddOpenApi();
builder.Services.AddScoped<IExhibitionsServices, ExhibitionsServices>();
builder.Services.AddScoped<IArtworksServices, ArtworksServices>();
builder.Services.AddScoped<ISouvenirsServices, SouvenirsServices>();

var app = builder.Build();

app.UseCors("OnlyFrontEnd");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "PW v1");
    });
}

app.UseStaticFiles();
app.UseHttpsRedirection();

app.MapExhibitionsEndpoints();
app.MapArtworksEndpoints();
app.MapSouvenirsEndpoints();

app.MapGet("/api/images/{filename}", (string filename, HttpContext context, IConfiguration config) =>
{
    var expectedApiKey = config.GetValue<string>("FrontendApiKey") ?? "";
    var providedApiKey = context.Request.Headers["X-API-KEY"].FirstOrDefault();

    if (providedApiKey != expectedApiKey)
    {
        return Results.Unauthorized();
    }

    var basePath = Path.Combine(Directory.GetCurrentDirectory(), "Images");
    var filePath = Path.Combine(basePath, filename);

    if (!filePath.StartsWith(basePath) || !File.Exists(filePath))
    {
        return Results.NotFound();
    }

    var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
    if (!provider.TryGetContentType(filePath, out var contentType))
    {
        contentType = "application/octet-stream";
    }

    return Results.File(filePath, contentType);
});

app.Run();