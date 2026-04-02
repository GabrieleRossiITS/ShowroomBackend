using Microsoft.AspNetCore.Http.HttpResults;
using PW.Models;

namespace PW.WebApi.Services
{
    public interface IArtworksServices
    {
        Task<IEnumerable<Artwork>> GetArtworksAsync(string language = "en");
        Task<ArtworkDetail?> GetArtworkByIdAsync(int id, string language = "en");
    }
}
