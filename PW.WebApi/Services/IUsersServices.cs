using PW.Models;

namespace PW.WebApi.Services
{
    public interface IUsersServices
    {
        Task<IEnumerable<User>> GetUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> CreateUserAsync(CreateUserRequest request);
        Task<User?> UpdateUserAsync(int id, UpdateUserRequest request);
        Task<bool> DeleteUserAsync(int id);
        Task<User?> LoginUserAsync(string email, string password);
    }
}
