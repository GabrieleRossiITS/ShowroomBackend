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

            group.MapGet("{id}", GetSouvenirByIdAsync)
                 .WithName("GetSouvenirById")
                 .WithDescription("Get souvenir product details");
        }

        public static async Task<Results<Ok<Souvenir>, NotFound>> GetSouvenirByIdAsync(string id, ISouvenirsServices service, HttpContext context)
        {
            var item = await service.GetSouvenirByIdAsync(id);

            if (item is null)
                return TypedResults.NotFound();

            var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
            item.Images = item.Images.Select(img => $"{baseUrl}{img}").ToList();

            return TypedResults.Ok(item);
        }
    }
}
