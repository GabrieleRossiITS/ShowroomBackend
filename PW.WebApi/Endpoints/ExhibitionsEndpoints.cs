using Microsoft.AspNetCore.Http.HttpResults;
using PW.Models;
using PW.WebApi.Services;

namespace PW.WebApi.Endpoints
{
    public static class ExhibitionsEndpoints
    {
        public static void MapExhibitionsEndpoints(this IEndpointRouteBuilder route)
        {
            var group = route.MapGroup("/api/v1/exhibitions")
                             .WithTags("Exhibitions");

            group.MapGet("", GetExhibitionsAsync)
                 .WithName("GetExhibitionsList")
                 .WithDescription("Get list of exhibitions");

            group.MapGet("{id:int}", GetExhibitionByIdAsync)
                 .WithName("GetExhibitionById")
                 .WithDescription("Get detailed exhibition information");
        }

        public static async Task<Results<Ok<IEnumerable<Exhibition>>, NotFound>> GetExhibitionsAsync(IExhibitionsServices service, HttpContext context)
        {
            var lang = context.Request.Headers["Accept-Language"].FirstOrDefault() ?? "en";
            var items = await service.GetExhibitionsAsync(lang);

            if (items is null || !items.Any())
                return TypedResults.NotFound();

            var result = items.Select(exhibition => new Exhibition
            {
                Id = exhibition.Id,
                Title = exhibition.Title,
                Location = exhibition.Location,
                MapsUrl = exhibition.MapsUrl,
                Status = exhibition.Status,
                StartDate = exhibition.StartDate,
                EndDate = exhibition.EndDate,
                Description = exhibition.Description,
                ImageUrl = exhibition.ImageUrl
            });

            return TypedResults.Ok(result);
        }

        public static async Task<Results<Ok<Exhibition>, NotFound>> GetExhibitionByIdAsync(int id, IExhibitionsServices service, HttpContext context)
        {
            var lang = context.Request.Headers["Accept-Language"].FirstOrDefault() ?? "en";
            var item = await service.GetExhibitionByIdAsync(id, lang);

            if (item is null)
                return TypedResults.NotFound();

            return TypedResults.Ok(item);
        }
    }
}
