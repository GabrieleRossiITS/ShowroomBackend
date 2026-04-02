using Dapper;
using Npgsql;
using PW.Models;
using System.Text.Json;

namespace PW.WebApi.Services
{
    public class SouvenirsServices : ISouvenirsServices
    {
        public readonly string _connstr;

        public SouvenirsServices(IConfiguration configuration)
        {
            _connstr = configuration.GetConnectionString("db") ?? string.Empty;
        }

        public async Task<Souvenir?> GetSouvenirByIdAsync(string id)
        {
            using var conn = new NpgsqlConnection(_connstr);

            string query = """
                SELECT
                    id                      AS "Id",
                    name                    AS "Name",
                    category                AS "Category",
                    price                   AS "Price",
                    inventory_in_stock      AS "Inventory.InStock",
                    inventory_quantity      AS "Inventory.QuantityAvailable",
                    images                  AS "Images",
                    short_description      AS "ShortDescription",
                    specifications          AS "Specifications",
                    related_items           AS "RelatedItems"
                FROM public.souvenirs
                WHERE id = @Id;
                """;

            var souvenir = await conn.QuerySingleOrDefaultAsync<dynamic>(query, new { Id = id });

            if (souvenir is null)
                return null;

            // Manually map the result including JSON fields
            var result = new Souvenir
            {
                Id = souvenir.Id,
                Name = souvenir.Name,
                Category = souvenir.Category,
                Price = souvenir.Price,
                Inventory = new SouvenirInventory
                {
                    InStock = souvenir.InventoryInStock,
                    QuantityAvailable = souvenir.InventoryQuantity
                },
                Images = JsonSerializer.Deserialize<List<string>>(souvenir.Images ?? "[]") ?? new List<string>(),
                ShortDescription = souvenir.ShortDescription,
                Specifications = JsonSerializer.Deserialize<Dictionary<string, object>>(souvenir.Specifications ?? "{}") ?? new Dictionary<string, object>(),
                RelatedItems = JsonSerializer.Deserialize<List<int>>(souvenir.RelatedItems ?? "[]") ?? new List<int>()
            };

            return result;
        }
    }
}
