using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using PW.Models;

namespace PW.WebApi.Services
{
    public class ExhibitionsServices : IExhibitionsServices
    {
        public readonly string _connstr;

        public ExhibitionsServices(IConfiguration configuration)
        {
            _connstr = configuration.GetConnectionString("db");
        }

        public async Task<Exhibition?> GetExhibitionByIdAsync(int id)
        {
            using var conn = new NpgsqlConnection(_connstr);

            string query = """
                SELECT
                    id                  AS "Id",
                    title               AS "Title",
                    location            AS "Location",
                    maps_url            AS "MapsUrl",
                    status              AS "Status",
                    start_date          AS "StartDate",
                    end_date            AS "EndDate",
                    description         AS "Description"
                FROM public.exhibitions
                WHERE id = @Id;
                """;

            var exhibition = await conn.QuerySingleOrDefaultAsync<Exhibition>(query, new { Id = id });
            
            if (exhibition is null)
                return null;

            // Fetch ticket tiers
            string tierQuery = """
                SELECT
                    id              AS "Id",
                    name            AS "Name",
                    price           AS "Price"
                FROM public.ticket_tiers
                WHERE exhibition_id = @ExhibitionId
                ORDER BY price;
                """;

            var tiers = await conn.QueryAsync<TicketTier>(tierQuery, new { ExhibitionId = id });
            exhibition.TicketTiers = tiers.ToList();

            return exhibition;
        }

        public async Task<SlotResponse?> GetExhibitionSlotsAsync(int id, DateTime date)
        {
            using var conn = new NpgsqlConnection(_connstr);

            // First verify exhibition exists
            var exhibition = await conn.QuerySingleOrDefaultAsync<Exhibition>(
                "SELECT id FROM public.exhibitions WHERE id = @Id;",
                new { Id = id });

            if (exhibition is null)
                return null;

            string query = """
                SELECT
                    time_slot           AS "Time",
                    remaining_tickets   AS "RemainingTickets",
                    is_available        AS "IsAvailable"
                FROM public.exhibition_slots
                WHERE exhibition_id = @ExhibitionId
                  AND slot_date = @Date
                ORDER BY time_slot;
                """;

            var slots = await conn.QueryAsync<TimeSlot>(query, 
                new { ExhibitionId = id, Date = date.Date });

            return new SlotResponse
            {
                RequestedDate = date.ToString("yyyy-MM-dd"),
                Slots = slots.ToList()
            };
        }
    }
}
