using eticaretsitesi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eticaretsitesi.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User> RegisterUserAsync(User user);
        Task<bool> ValidateUserAsync(string email, string password);
        Task<User> UpdateUserAsync(User user);
        Task DeleteUserAsync(int id);
    }
}
