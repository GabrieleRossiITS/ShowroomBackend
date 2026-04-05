using Microsoft.AspNetCore.Http.HttpResults;
using PW.Models;
using PW.WebApi.Services;

namespace PW.WebApi.Endpoints
{
    public static class ArtworksEndpoints
    {
        public static void MapArtworksEndpoints(this IEndpointRouteBuilder route)
        {
            var group = route.MapGroup("/api/v1/artworks")
                             .WithTags("Artworks")
                             .RequireRateLimiting("BaseRule");

            group.MapGet("", GetArtworksAsync)
                 .WithName("GetArtworksList")
                 .WithDescription("Get list of artworks for gallery");

            group.MapGet("{id:int}", GetArtworkByIdAsync)
                 .WithName("GetArtworkById")
                 .WithDescription("Get detailed artwork information");
        }

        public static async Task<Results<Ok<IEnumerable<Artwork>>, NotFound>> GetArtworksAsync(IArtworksServices service, HttpContext context)
        {
            var lang = context.Request.Headers["Accept-Language"].FirstOrDefault() ?? "en";
            var items = await service.GetArtworksAsync(lang);

            if (items is null || !items.Any())
                return TypedResults.NotFound();

            var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
            var result = items.Select(artwork => new Artwork
            {
                Id = artwork.Id,
                ArchiveId = artwork.ArchiveId,
                Title = artwork.Title,
                Description = artwork.Description,
                Year = artwork.Year,
                HistoricalPeriod = artwork.HistoricalPeriod,
                Support = artwork.Support,
                Camera = artwork.Camera,
                Dimensions = artwork.Dimensions,
                ImageUrl = $"{baseUrl}{artwork.ImageUrl}"
            });

            return TypedResults.Ok(result);
        }

        public static async Task<Results<Ok<Artwork>, NotFound>> GetArtworkByIdAsync(int id, IArtworksServices service, HttpContext context)
        {
            var lang = context.Request.Headers["Accept-Language"].FirstOrDefault() ?? "en";
            var item = await service.GetArtworkByIdAsync(id, lang);

            if (item is null)
                return TypedResults.NotFound();

            var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
            item.ImageUrl = $"{baseUrl}{item.ImageUrl}";

            return TypedResults.Ok(item);
        }
    }
}
