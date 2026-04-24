using eticaretsitesi.Data.Repositories.Interfaces;
using eticaretsitesi.Models;
using eticaretsitesi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eticaretsitesi.Services.Managers
{
    public class UserManager : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _unitOfWork.Users.GetAllAsync(filter: null, u => u.Role!);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _unitOfWork.Users.GetAsync(u => u.Id == id, u => u.Role!);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _unitOfWork.Users.GetAsync(u => u.Email == email, u => u.Role!);
        }

        public async Task<User> RegisterUserAsync(User user)
        {
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveAsync();
            return user;
        }

        public async Task<bool> ValidateUserAsync(string email, string password)
        {
            // İleride şifreler hash'lenebilir. Şu an plain-text olarak bakıyoruz.
            var user = await GetUserByEmailAsync(email);
            return user != null && user.Password == password;
        }

        public async Task<User> UpdateUserAsync(User user)
        {
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();
            return user;
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user != null)
            {
                _unitOfWork.Users.Remove(user);
                await _unitOfWork.SaveAsync();
            }
        }
    }
}
