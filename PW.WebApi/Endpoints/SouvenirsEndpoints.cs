using Microsoft.AspNetCore.Http.HttpResults;
using PW.Models;
using PW.WebApi.Services;

namespace PW.WebApi.Endpoints
{
    public static class SouvenirsEndpoints
    {
        public static void MapSouvenirsEndpoints(this IEndpointRouteBuilder route)
        {
            var group = route.MapGroup("/api/v1/souvenirs")
                             .WithTags("Souvenirs");

            group.MapGet("", GetSouvenirsAsync)
                 .WithName("GetSouvenirsList")
                 .WithDescription("Get list of souvenirs");

            group.MapGet("{id:int}", GetSouvenirByIdAsync)
                 .WithName("GetSouvenirById")
                 .WithDescription("Get detailed souvenir information");
        }

        public static async Task<Results<Ok<IEnumerable<Souvenir>>, NotFound>> GetSouvenirsAsync(ISouvenirsServices service, HttpContext context)
        {
            var items = await service.GetSouvenirsAsync();

            if (items is null || !items.Any())
                return TypedResults.NotFound();

            var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
            var result = items.Select(souvenir => new Souvenir
            {
                Id = souvenir.Id,
                Name = souvenir.Name,
                ShortDescription = souvenir.ShortDescription,
                FullDescription = souvenir.FullDescription,
                Category = souvenir.Category,
                Price = souvenir.Price,
                InStock = souvenir.InStock,
                QuantityAvailable = souvenir.QuantityAvailable,
                ImageUrl = $"{baseUrl}{souvenir.ImageUrl}"
            });

            return TypedResults.Ok(result);
        }

        public static async Task<Results<Ok<Souvenir>, NotFound>> GetSouvenirByIdAsync(int id, ISouvenirsServices service, HttpContext context)
        {
            var item = await service.GetSouvenirByIdAsync(id);

            if (item is null)
                return TypedResults.NotFound();

            var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
            item.ImageUrl = $"{baseUrl}{item.ImageUrl}";

            return TypedResults.Ok(item);
        }
    }
}
