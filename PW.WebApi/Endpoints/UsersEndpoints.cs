using Microsoft.AspNetCore.Http.HttpResults;
using PW.Models;
using PW.WebApi.Services;

namespace PW.WebApi.Endpoints
{
    public static class UsersEndpoints
    {
        public record LoginRequest(string Email, string Password);

        public static void MapUsersEndpoints(this IEndpointRouteBuilder route)
        {
            var group = route.MapGroup("/api/v1/users")
                             .WithTags("Users");

            group.MapPost("login", LoginUserAsync)
                 .WithName("LoginUser")
                 .WithDescription("Authenticate user and login");

            group.MapGet("", GetUsersAsync)
                 .WithName("GetUsersList")
                 .WithDescription("Get list of all users");

            group.MapGet("{id:int}", GetUserByIdAsync)
                 .WithName("GetUserById")
                 .WithDescription("Get user by ID");

            group.MapPost("", CreateUserAsync)
                 .WithName("CreateUser")
                 .WithDescription("Create a new user");

            group.MapPut("{id:int}", UpdateUserAsync)
                 .WithName("UpdateUser")
                 .WithDescription("Update user information");

            group.MapPatch("{id:int}", PatchUserAsync)
                 .WithName("PatchUser")
                 .WithDescription("Partially update user information");

            group.MapDelete("{id:int}", DeleteUserAsync)
                 .WithName("DeleteUser")
                 .WithDescription("Delete a user");
        }

        // --- DA QUI IN POI, TUTTI I RITORNI SONO UserResponse ---

        public static async Task<Results<Ok<UserResponse>, UnauthorizedHttpResult, BadRequest<string>>> LoginUserAsync(LoginRequest request, IUsersServices service, ILogger<Program> logger)
        {
            logger.LogInformation("POST /api/v1/users/login - Richiesta di login per {Email}", request.Email);

            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return TypedResults.BadRequest("Email and Password are required");
            }

            try
            {
                var user = await service.LoginUserAsync(request.Email, request.Password);

                if (user is null)
                {
                    return TypedResults.Unauthorized();
                }

                var safeUser = new UserResponse(user.Id, user.FirstName, user.LastName, user.Email, user.CreatedAt, user.UpdatedAt);
                return TypedResults.Ok(safeUser);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "POST /api/v1/users/login - Errore durante il login");
                throw;
            }
        }

        public static async Task<Results<Ok<IEnumerable<UserResponse>>, NotFound>> GetUsersAsync(IUsersServices service, ILogger<Program> logger)
        {
            logger.LogInformation("GET /api/v1/users - Richiesta lista utenti");
            try
            {
                var users = await service.GetUsersAsync();

                // Mappiamo la lista di User in lista di UserResponse
                var safeUsers = users.Select(u => new UserResponse(u.Id, u.FirstName, u.LastName, u.Email, u.CreatedAt, u.UpdatedAt));

                return TypedResults.Ok(safeUsers);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "GET /api/v1/users - Errore durante il recupero degli utenti");
                throw;
            }
        }

        public static async Task<Results<Ok<UserResponse>, NotFound>> GetUserByIdAsync(int id, IUsersServices service, ILogger<Program> logger)
        {
            logger.LogInformation("GET /api/v1/users/{Id} - Richiesta utente", id);
            try
            {
                var user = await service.GetUserByIdAsync(id);
                if (user is null)
                {
                    logger.LogWarning("GET /api/v1/users/{Id} - Utente non trovato", id);
                    return TypedResults.NotFound();
                }

                var safeUser = new UserResponse(user.Id, user.FirstName, user.LastName, user.Email, user.CreatedAt, user.UpdatedAt);
                return TypedResults.Ok(safeUser);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "GET /api/v1/users/{Id} - Errore durante il recupero dell'utente", id);
                throw;
            }
        }

        public static async Task<Results<Ok<UserResponse>, BadRequest<string>>> CreateUserAsync(CreateUserRequest request, IUsersServices service, ILogger<Program> logger)
        {
            logger.LogInformation("POST /api/v1/users - Richiesta creazione utente: {Email}", request.Email);
            try
            {
                var user = await service.CreateUserAsync(request);
                if (user is null)
                {
                    return TypedResults.BadRequest("User creation failed or email already exists");
                }

                logger.LogInformation("POST /api/v1/users - Utente {Id} creato con successo", user.Id);
                var safeUser = new UserResponse(user.Id, user.FirstName, user.LastName, user.Email, user.CreatedAt, user.UpdatedAt);
                return TypedResults.Ok(safeUser);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "POST /api/v1/users - Errore durante la creazione dell'utente");
                throw;
            }
        }

        public static async Task<Results<Ok<UserResponse>, NotFound, BadRequest<string>>> UpdateUserAsync(int id, UpdateUserRequest request, IUsersServices service, ILogger<Program> logger)
        {
            logger.LogInformation("PUT /api/v1/users/{Id} - Richiesta aggiornamento utente", id);

            if (id <= 0)
            {
                return TypedResults.BadRequest("Invalid user ID");
            }

            try
            {
                var user = await service.UpdateUserAsync(id, request);
                if (user is null)
                {
                    return TypedResults.NotFound();
                }

                logger.LogInformation("PUT /api/v1/users/{Id} - Utente aggiornato con successo", id);
                var safeUser = new UserResponse(user.Id, user.FirstName, user.LastName, user.Email, user.CreatedAt, user.UpdatedAt);
                return TypedResults.Ok(safeUser);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "PUT /api/v1/users/{Id} - Errore durante l'aggiornamento", id);
                throw;
            }
        }

        public static async Task<Results<Ok<UserResponse>, NotFound, BadRequest<string>>> PatchUserAsync(int id, UpdateUserRequest request, IUsersServices service, ILogger<Program> logger)
        {
            logger.LogInformation("PATCH /api/v1/users/{Id} - Richiesta aggiornamento parziale", id);

            if (id <= 0) return TypedResults.BadRequest("Invalid user ID");

            try
            {
                var user = await service.UpdateUserAsync(id, request);
                if (user is null) return TypedResults.NotFound();

                logger.LogInformation("PATCH /api/v1/users/{Id} - Utente aggiornato parzialmente con successo", id);
                var safeUser = new UserResponse(user.Id, user.FirstName, user.LastName, user.Email, user.CreatedAt, user.UpdatedAt);
                return TypedResults.Ok(safeUser);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "PATCH /api/v1/users/{Id} - Errore durante l'aggiornamento parziale", id);
                throw;
            }
        }

        public static async Task<Results<Ok, NotFound, BadRequest<string>>> DeleteUserAsync(int id, IUsersServices service, ILogger<Program> logger)
        {
            logger.LogInformation("DELETE /api/v1/users/{Id} - Eliminazione utente", id);

            if (id <= 0)
            {
                logger.LogWarning("DELETE /api/v1/users/{Id} - ID non valido", id);
                return TypedResults.BadRequest("Invalid user ID");
            }

            try
            {
                var result = await service.DeleteUserAsync(id);

                if (!result)
                {
                    logger.LogWarning("DELETE /api/v1/users/{Id} - Utente non trovato", id);
                    return TypedResults.NotFound();
                }

                logger.LogInformation("DELETE /api/v1/users/{Id} - Utente eliminato con successo", id);
                return TypedResults.Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "DELETE /api/v1/users/{Id} - Errore durante l'eliminazione", id);
                throw;
            }
        }
    }
}