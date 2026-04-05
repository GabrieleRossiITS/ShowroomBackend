using PW.Models;

namespace PW.WebApi.Services
{
    public interface ISouvenirsServices
    {
        Task<IEnumerable<Souvenir>> GetSouvenirsAsync(string language = "en");
        Task<Souvenir?> GetSouvenirByIdAsync(int id, string language = "en");
    }
}
