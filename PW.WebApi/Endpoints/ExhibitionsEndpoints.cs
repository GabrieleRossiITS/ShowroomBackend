using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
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

            group.MapGet("{id:int}", GetExhibitionByIdAsync)
                 .WithName("GetExhibitionById")
                 .WithDescription("Get exhibition details with ticket tiers");

            group.MapGet("{id:int}/slots", GetExhibitionSlotsAsync)
                 .WithName("GetExhibitionSlots")
                 .WithDescription("Get available time slots for a specific date");
        }

        public static async Task<Results<Ok<Exhibition>, NotFound>> GetExhibitionByIdAsync(int id, IExhibitionsServices service)
        {
            var item = await service.GetExhibitionByIdAsync(id);
            return item is null ? TypedResults.NotFound() : TypedResults.Ok(item);
        }

        public static async Task<Results<Ok<SlotResponse>, NotFound, BadRequest>> GetExhibitionSlotsAsync(int id, [FromQuery] string date, IExhibitionsServices service)
        {
            if (!DateTime.TryParse(date, out var requestedDate))
                return TypedResults.BadRequest();

            var slots = await service.GetExhibitionSlotsAsync(id, requestedDate);
            return slots is null ? TypedResults.NotFound() : TypedResults.Ok(slots);
        }
    }
}
