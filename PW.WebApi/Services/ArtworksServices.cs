using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using PW.Models;

namespace PW.WebApi.Services
{
    public class ArtworksServices : IArtworksServices
    {
        public readonly string _connstr;
        private readonly ILogger<ArtworksServices> _logger;

        public ArtworksServices(IConfiguration configuration, ILogger<ArtworksServices> logger)
        {
            _connstr = configuration.GetConnectionString("db") ?? string.Empty;
            _logger = logger;
        }

        public async Task<IEnumerable<Artwork>> GetArtworksAsync(string language = "en")
        {
            _logger.LogInformation("Recupero lista opere d'arte in lingua: {Language}", language);

            using var conn = new NpgsqlConnection(_connstr);

            string query = """
                SELECT 
                    a.id                                                    AS Id,
                    a.archive_id                                            AS ArchiveId,
                    a.year                                                  AS Year,
                    a.image_url                                             AS ImageUrl,
                    a.dimensions                                            AS Dimensions,
                    COALESCE(t.title, t_en.title)                           AS Title,
                    COALESCE(t.description, t_en.description)               AS Description,
                    COALESCE(t.historical_period, t_en.historical_period)   AS HistoricalPeriod,
                    COALESCE(t.support, t_en.support)                       AS Support,
                    COALESCE(t.camera, t_en.camera)                         AS Camera
                FROM 
                    public.artworks a
                LEFT JOIN 
                    public.artwork_translations t ON a.id = t.artwork_id AND t.language_code = @LanguageCode
                LEFT JOIN 
                    public.artwork_translations t_en ON a.id = t_en.artwork_id AND t_en.language_code = 'en'
                ORDER BY 
                    a.year DESC;
                """;

            try
            {
                var result = await conn.QueryAsync<Artwork>(query, new { LanguageCode = language });
                var count = result.Count();
                _logger.LogInformation("Recuperate {Count} opere d'arte in lingua {Language}", count, language);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore durante il recupero della lista opere d'arte in lingua {Language}", language);
                throw;
            }
        }

        public async Task<Artwork?> GetArtworkByIdAsync(int id, string language = "en")
        {
            _logger.LogInformation("Recupero opera d'arte con ID: {Id} in lingua: {Language}", id, language);

            using var conn = new NpgsqlConnection(_connstr);

            string query = """
                SELECT 
                    a.id                                                    AS Id,
                    a.archive_id                                            AS ArchiveId,
                    a.year                                                  AS Year,
                    a.image_url                                             AS ImageUrl,
                    a.dimensions                                            AS Dimensions,
                    COALESCE(t.title, t_en.title)                           AS Title,
                    COALESCE(t.description, t_en.description)               AS Description,
                    COALESCE(t.historical_period, t_en.historical_period)   AS HistoricalPeriod,
                    COALESCE(t.support, t_en.support)                       AS Support,
                    COALESCE(t.camera, t_en.camera)                         AS Camera
                FROM 
                    public.artworks a
                LEFT JOIN 
                    public.artwork_translations t ON a.id = t.artwork_id AND t.language_code = @LanguageCode
                LEFT JOIN 
                    public.artwork_translations t_en ON a.id = t_en.artwork_id AND t_en.language_code = 'en'
                WHERE 
                    a.id = @Id;
                """;

            try
            {
                var result = await conn.QuerySingleOrDefaultAsync<Artwork>(query, new { Id = id, LanguageCode = language });

                if (result is null)
                {
                    _logger.LogWarning("Opera d'arte con ID {Id} non trovata", id);
                }
                else
                {
                    _logger.LogInformation("Opera d'arte {Id} ({Title}) recuperata", id, result.Title);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore durante il recupero dell'opera d'arte con ID {Id}", id);
                throw;
            }
        }
    }
}

