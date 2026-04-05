using Dapper;
using Npgsql;
using PW.Models;

namespace PW.WebApi.Services
{
    public class SouvenirsServices : ISouvenirsServices
    {
        public readonly string _connstr;
        private readonly ILogger<SouvenirsServices> _logger;

        public SouvenirsServices(IConfiguration configuration, ILogger<SouvenirsServices> logger)
        {
            _connstr = configuration.GetConnectionString("db") ?? string.Empty;
            _logger = logger;
        }

        public async Task<IEnumerable<Souvenir>> GetSouvenirsAsync(string language = "en")
        {
            _logger.LogInformation("Recupero lista souvenir in lingua: {Language}", language);

            using var conn = new NpgsqlConnection(_connstr);

            string query = """
                SELECT 
                    s.id                                                    AS Id,
                    s.category_id                                           AS CategoryId,
                    s.price                                                 AS Price,
                    s.in_stock                                              AS InStock,
                    s.quantity_available                                    AS QuantityAvailable,
                    s.image_url                                             AS ImageUrl,
                    COALESCE(t.name, t_en.name)                             AS Name,
                    COALESCE(t.short_description, t_en.short_description)   AS ShortDescription,
                    COALESCE(t.full_description, t_en.full_description)     AS FullDescription,
                    COALESCE(t.specifications, t_en.specifications)         AS Specifications
                FROM 
                    public.souvenirs s
                LEFT JOIN 
                    public.souvenir_translations t ON s.id = t.souvenir_id AND t.language_code = @LanguageCode
                LEFT JOIN 
                    public.souvenir_translations t_en ON s.id = t_en.souvenir_id AND t_en.language_code = 'en'
                ORDER BY 
                    s.id ASC;
                """;

            try
            {
                var result = await conn.QueryAsync<Souvenir>(query, new { LanguageCode = language });
                var count = result.Count();
                _logger.LogInformation("Recuperati {Count} souvenir in lingua {Language}", count, language);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore durante il recupero della lista souvenir in lingua {Language}", language);
                throw;
            }
        }

        public async Task<Souvenir?> GetSouvenirByIdAsync(int id, string language = "en")
        {
            _logger.LogInformation("Recupero souvenir con ID: {Id} in lingua: {Language}", id, language);

            using var conn = new NpgsqlConnection(_connstr);

            string query = """
                SELECT 
                    s.id                                                    AS Id,
                    s.category_id                                           AS CategoryId,
                    s.price                                                 AS Price,
                    s.in_stock                                              AS InStock,
                    s.quantity_available                                    AS QuantityAvailable,
                    s.image_url                                             AS ImageUrl,
                    COALESCE(t.name, t_en.name)                             AS Name,
                    COALESCE(t.short_description, t_en.short_description)   AS ShortDescription,
                    COALESCE(t.full_description, t_en.full_description)     AS FullDescription,
                    COALESCE(t.specifications, t_en.specifications)         AS Specifications
                FROM 
                    public.souvenirs s
                LEFT JOIN 
                    public.souvenir_translations t ON s.id = t.souvenir_id AND t.language_code = @LanguageCode
                LEFT JOIN 
                    public.souvenir_translations t_en ON s.id = t_en.souvenir_id AND t_en.language_code = 'en'
                WHERE 
                    s.id = @Id;
                """;

            try
            {
                var result = await conn.QuerySingleOrDefaultAsync<Souvenir>(query, new { Id = id, LanguageCode = language });

                if (result is null)
                {
                    _logger.LogWarning("Souvenir con ID {Id} non trovato", id);
                }
                else
                {
                    _logger.LogInformation("Souvenir {Id} ({Name}) recuperato", id, result.Name);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore durante il recupero del souvenir con ID {Id}", id);
                throw;
            }
        }
    }
}
