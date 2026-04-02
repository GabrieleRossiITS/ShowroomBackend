using Microsoft.AspNetCore.Http.HttpResults;
using PW.Models;

namespace PW.WebApi.Services
{
    public interface IExhibitionsServices
    {
        Task<Exhibition?> GetExhibitionByIdAsync(int id);
        Task<SlotResponse?> GetExhibitionSlotsAsync(int id, DateTime date);
    }
}
