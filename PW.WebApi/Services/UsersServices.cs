using Dapper;
using Npgsql;
using PW.Models;

namespace PW.WebApi.Services
{
    public class UsersServices : IUsersServices
    {
        public readonly string _connstr;
        private readonly ILogger<UsersServices> _logger;

        public UsersServices(IConfiguration configuration, ILogger<UsersServices> logger)
        {
            _connstr = configuration.GetConnectionString("db") ?? string.Empty;
            _logger = logger;
        }

        public async Task<IEnumerable<User>> GetUsersAsync()
        {
            _logger.LogInformation("Recupero lista utenti");

            using var conn = new NpgsqlConnection(_connstr);

            string query = """
                SELECT
                    id              AS "Id",
                    first_name      AS "FirstName",
                    last_name       AS "LastName",
                    email           AS "Email",
                    password_hash   AS "PasswordHash",
                    created_at      AS "CreatedAt",
                    updated_at      AS "UpdatedAt"
                FROM public.users
                ORDER BY id;
                """;

            try
            {
                var users = await conn.QueryAsync<User>(query);
                var count = users.Count();
                _logger.LogInformation("Recuperati {Count} utenti", count);
                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore durante il recupero della lista utenti");
                throw;
            }
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            _logger.LogInformation("Recupero utente con ID: {Id}", id);

            using var conn = new NpgsqlConnection(_connstr);

            string query = """
                SELECT
                    id              AS "Id",
                    first_name      AS "FirstName",
                    last_name       AS "LastName",
                    email           AS "Email",
                    password_hash   AS "PasswordHash",
                    created_at      AS "CreatedAt",
                    updated_at      AS "UpdatedAt"
                FROM public.users
                WHERE id = @Id;
                """;

            try
            {
                var user = await conn.QuerySingleOrDefaultAsync<User>(query, new { Id = id });

                if (user is null)
                {
                    _logger.LogWarning("Utente con ID {Id} non trovato", id);
                }
                else
                {
                    _logger.LogInformation("Utente {Id} recuperato con successo", id);
                }

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore durante il recupero dell'utente con ID {Id}", id);
                throw;
            }
        }

        public async Task<User?> CreateUserAsync(CreateUserRequest request)
        {
            _logger.LogInformation("Creazione nuovo utente con email: {Email}", request.Email);

            using var conn = new NpgsqlConnection(_connstr);

            string checkEmailQuery = "SELECT COUNT(1) FROM public.users WHERE email = @Email;";

            try
            {
                int emailExists = await conn.ExecuteScalarAsync<int>(checkEmailQuery, new { Email = request.Email });
                if (emailExists > 0)
                {
                    _logger.LogWarning("Creazione fallita: L'email {Email} è già in uso", request.Email);
                    return null;
                }

                string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                string insertQuery = """
                    INSERT INTO public.users (first_name, last_name, email, password_hash)
                    VALUES (@FirstName, @LastName, @Email, @PasswordHash)
                    RETURNING 
                        id              AS "Id",
                        first_name      AS "FirstName",
                        last_name       AS "LastName",
                        email           AS "Email",
                        password_hash   AS "PasswordHash",
                        created_at      AS "CreatedAt",
                        updated_at      AS "UpdatedAt";
                    """;

                var parameters = new
                {
                    request.FirstName,
                    request.LastName,
                    request.Email,
                    PasswordHash = passwordHash
                };

                var newUser = await conn.QuerySingleAsync<User>(insertQuery, parameters);
                _logger.LogInformation("Utente creato con successo con ID {Id}", newUser.Id);

                return newUser;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore durante la creazione dell'utente con email {Email}", request.Email);
                throw;
            }
        }

        public async Task<User?> UpdateUserAsync(int id, UpdateUserRequest request)
        {
            _logger.LogInformation("Aggiornamento utente con ID: {Id}", id);

            using var conn = new NpgsqlConnection(_connstr);

            string checkEmailQuery = "SELECT COUNT(1) FROM public.users WHERE email = @Email AND id != @Id;";

            try
            {
                int emailExists = await conn.ExecuteScalarAsync<int>(checkEmailQuery, new { Email = request.Email, Id = id });
                if (emailExists > 0)
                {
                    _logger.LogWarning("Aggiornamento fallito: L'email {Email} è già in uso da un altro utente", request.Email);
                    return null;
                }

                string updateQuery = """
                    UPDATE public.users
                    SET 
                        first_name = COALESCE(@FirstName, first_name),
                        last_name = COALESCE(@LastName, last_name),
                        email = COALESCE(@Email, email),
                        updated_at = CURRENT_TIMESTAMP
                    WHERE id = @Id
                    RETURNING 
                        id              AS "Id",
                        first_name      AS "FirstName",
                        last_name       AS "LastName",
                        email           AS "Email",
                        password_hash   AS "PasswordHash",
                        created_at      AS "CreatedAt",
                        updated_at      AS "UpdatedAt";
                    """;

                var parameters = new
                {
                    Id = id,
                    request.FirstName,
                    request.LastName,
                    request.Email
                };

                var updatedUser = await conn.QuerySingleOrDefaultAsync<User>(updateQuery, parameters);

                if (updatedUser is null)
                {
                    _logger.LogWarning("Tentativo di aggiornamento fallito per utente inesistente con ID {Id}", id);
                }

                if (updatedUser is not null)
                {
                    _logger.LogInformation("Utente {Id} aggiornato con successo", id);
                }

                return updatedUser;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore durante l'aggiornamento dell'utente con ID {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            _logger.LogInformation("Eliminazione utente con ID: {Id}", id);

            using var conn = new NpgsqlConnection(_connstr);

            try
            {
                string deleteQuery = """
                    DELETE FROM public.users
                    WHERE id = @Id;
                    """;

                var rowsAffected = await conn.ExecuteAsync(deleteQuery, new { Id = id });

                if (rowsAffected > 0)
                {
                    _logger.LogInformation("Utente {Id} eliminato con successo", id);
                }
                else
                {
                    _logger.LogWarning("Tentativo di eliminare utente inesistente con ID {Id}", id);
                }

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore durante l'eliminazione dell'utente con ID {Id}", id);
                throw;
            }
        }

        public async Task<User?> LoginUserAsync(string email, string password)
        {
            _logger.LogInformation("Tentativo di login per l'email: {Email}", email);

            using var conn = new NpgsqlConnection(_connstr);

            // AGGIUNTO: created_at e updated_at per popolare correttamente il DTO Response
            string query = """
                SELECT 
                    id              AS "Id",
                    first_name      AS "FirstName",
                    last_name       AS "LastName",
                    email           AS "Email",
                    password_hash   AS "PasswordHash",
                    created_at      AS "CreatedAt",
                    updated_at      AS "UpdatedAt"
                FROM public.users
                WHERE email = @Email;
                """;

            try
            {
                var user = await conn.QuerySingleOrDefaultAsync<User>(query, new { Email = email });

                if (user is null)
                {
                    _logger.LogWarning("Login fallito: utente non trovato per l'email {Email}", email);
                    return null;
                }

                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

                if (!isPasswordValid)
                {
                    _logger.LogWarning("Login fallito: password errata per l'email {Email}", email);
                    return null;
                }

                _logger.LogInformation("Login effettuato con successo per l'utente {Id}", user.Id);
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore durante il login per l'email {Email}", email);
                throw;
            }
        }
    }
}