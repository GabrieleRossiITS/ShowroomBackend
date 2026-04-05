using Dapper;
using Npgsql;
using PW.Models;

namespace PW.WebApi.Services
{
    public class ExhibitionsServices : IExhibitionsServices
    {
        public readonly string _connstr;
        private readonly ILogger<ExhibitionsServices> _logger;

        public ExhibitionsServices(IConfiguration configuration, ILogger<ExhibitionsServices> logger)
        {
            _connstr = configuration.GetConnectionString("db") ?? string.Empty;
            _logger = logger;
        }

        public async Task<IEnumerable<Exhibition>> GetExhibitionsAsync(string language = "en")
        {
            using var conn = new NpgsqlConnection(_connstr);

            string query = """
                SELECT 
                    e.id                                                    AS Id,
                    e.location                                              AS Location,
                    e.maps_url                                              AS MapsUrl,
                    e.status                                                AS Status,
                    e.start_date                                            AS StartDate,
                    e.end_date                                              AS EndDate,
                    COALESCE(t.title, t_en.title)                           AS Title,
                    COALESCE(t.description, t_en.description)               AS Description,                
                    e.image_url                                             AS ImageUrl
                FROM 
                    public.exhibitions e
                LEFT JOIN 
                    public.exhibition_translations t ON e.id = t.exhibition_id AND t.language_code = @LanguageCode
                LEFT JOIN 
                    public.exhibition_translations t_en ON e.id = t_en.exhibition_id AND t_en.language_code = 'en'
                ORDER BY 
                    e.start_date DESC;
                """;

            return await conn.QueryAsync<Exhibition>(query, new { LanguageCode = language });
        }

        public async Task<Exhibition?> GetExhibitionByIdAsync(int id, string language = "en")
        {
            _logger.LogInformation("Recupero esposizione con ID: {Id} in lingua: {Language}", id, language);

            using var conn = new NpgsqlConnection(_connstr);

            string query = """
                SELECT 
                    e.id                                                    AS Id,
                    e.location                                              AS Location,
                    e.maps_url                                              AS MapsUrl,
                    e.status                                                AS Status,
                    e.start_date                                            AS StartDate,
                    e.end_date                                              AS EndDate,
                    COALESCE(t.title, t_en.title)                           AS Title,
                    COALESCE(t.description, t_en.description)               AS Description,                
                    e.image_url                                             AS ImageUrl
                FROM 
                    public.exhibitions e
                LEFT JOIN 
                    public.exhibition_translations t ON e.id = t.exhibition_id AND t.language_code = @LanguageCode
                LEFT JOIN 
                    public.exhibition_translations t_en ON e.id = t_en.exhibition_id AND t_en.language_code = 'en'
                WHERE 
                    e.id = @Id;
                """;

            try
            {
                var exhibition = await conn.QuerySingleOrDefaultAsync<Exhibition>(query, new { Id = id, LanguageCode = language });

                if (exhibition is null)
                {
                    _logger.LogWarning("Esposizione con ID {Id} non trovata", id);
                    return null;
                }

                _logger.LogInformation("Esposizione {Id} recuperata con titolo: {Title}", id, exhibition.Title);

                string ticketsQuery = """
                    SELECT 
                        tk.id                                                   AS Id,
                        tk.price                                                AS Price,
                        tk.remaining_tickets                                    AS RemainingTickets,
                        tk.is_available                                         AS IsAvailable,
                        tk.date_time                                            AS DateTime,
                        
                        -- Da qui in poi inizia il TicketTier
                        tk.tier_id                                              AS Id,
                        COALESCE(tt.name, tt_en.name)                           AS Name,
                        COALESCE(tt.description, tt_en.description)             AS Description
                    FROM 
                        public.tickets tk
                    JOIN 
                        public.ticket_tier_translations tt ON tk.tier_id = tt.ticket_tier_id AND tt.language_code = @LanguageCode
                    LEFT JOIN 
                        public.ticket_tier_translations tt_en ON tk.tier_id = tt_en.ticket_tier_id AND tt_en.language_code = 'en'
                    WHERE 
                        tk.exhibition_id = @Id
                    ORDER BY 
                        tk.date_time ASC;
                    """;

                var ticketsData = await conn.QueryAsync<Ticket, TicketTier, Ticket>(
                    ticketsQuery,
                    (ticket, tier) =>
                    {
                        ticket.Tier = tier;
                        return ticket;
                    },
                    new { Id = id, LanguageCode = language },
                    splitOn: "Id"
                );

                if (ticketsData != null && ticketsData.Any())
                {
                    var tickets = ticketsData.ToList();
                    exhibition.Tickets = tickets;
                    _logger.LogInformation("Recuperati {Count} biglietti per l'esposizione {Id}", tickets.Count, id);
                }

                return exhibition;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore durante il recupero dell'esposizione con ID {Id}", id);
                throw;
            }
        }
    }
}
