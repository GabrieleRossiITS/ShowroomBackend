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

        public ArtworksServices(IConfiguration configuration)
        {
            _connstr = configuration.GetConnectionString("db") ?? string.Empty;
        }

        public async Task<IEnumerable<Artwork>> GetArtworksAsync(string language = "en")
        {
            using var conn = new NpgsqlConnection(_connstr);

            string query = """
                SELECT
                    a.id                      AS "Id",
                    a.archive_id              AS "ArchiveId",
                    COALESCE(at.title, a.title_en)  AS "Title",
                    a.year                    AS "Year",
                    a.is_original             AS "IsOriginal",
                    a.image_url               AS "ImageUrl",
                    COALESCE(at.description, a.description_en) AS "Description",
                    CASE WHEN at.id IS NULL THEN true ELSE false END AS "IsFallback"
                FROM public.artworks a
                LEFT JOIN public.artwork_translations at 
                    ON a.id = at.artwork_id AND at.language_code = @Language
                ORDER BY a.id;
                """;

            return await conn.QueryAsync<Artwork>(query, new { Language = language });
        }

        public async Task<ArtworkDetail?> GetArtworkByIdAsync(int id, string language = "en")
        {
            using var conn = new NpgsqlConnection(_connstr);

            string query = """
                SELECT
                    a.archive_id              AS "ArchiveId",
                    COALESCE(at.title, a.title_en)  AS "Title",
                    a.year                    AS "Year",
                    a.is_original             AS "IsOriginal",
                    a.image_url               AS "ImageUrl",
                    COALESCE(at.description, a.description_en) AS "Description",
                    a.location                AS "Context.Location",
                    a.historical_period       AS "Context.HistoricalPeriod",
                    a.support                 AS "TechnicalInfo.Support",
                    a.camera                  AS "TechnicalInfo.Camera",
                    a.dimensions              AS "TechnicalInfo.Dimensions"
                FROM public.artworks a
                LEFT JOIN public.artwork_translations at 
                    ON a.id = at.artwork_id AND at.language_code = @Language
                WHERE a.id = @Id;
                """;

            return await conn.QuerySingleOrDefaultAsync<ArtworkDetail>(query, new { Id = id, Language = language });
        }
    }
}

