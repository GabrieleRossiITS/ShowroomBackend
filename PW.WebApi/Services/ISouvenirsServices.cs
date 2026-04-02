using PW.Models;

namespace PW.WebApi.Services
{
    public interface ISouvenirsServices
    {
        Task<Souvenir?> GetSouvenirByIdAsync(string id);
    }
}
