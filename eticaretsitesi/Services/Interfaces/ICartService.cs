using eticaretsitesi.Models;
using System.Threading.Tasks;

namespace eticaretsitesi.Services.Interfaces
{
    public interface ICartService
    {
        Task<Cart?> GetCartByUserIdAsync(int userId);
        Task<Cart> CreateCartForUserAsync(int userId);
        Task AddToCartAsync(int cartId, int productId, int quantity, decimal price);
        Task RemoveFromCartAsync(int cartItemId);
        Task ClearCartAsync(int cartId);
    }
}
