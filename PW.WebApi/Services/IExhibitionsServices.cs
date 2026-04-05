using PW.Models;

namespace PW.WebApi.Services
{
    public interface IExhibitionsServices
    {
        Task<IEnumerable<Exhibition>> GetExhibitionsAsync(string language = "en");
        Task<Exhibition?> GetExhibitionByIdAsync(int id, string language = "en");
    }
}
