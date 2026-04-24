using eticaretsitesi.Data.Repositories.Interfaces;
using eticaretsitesi.Models;
using eticaretsitesi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace eticaretsitesi.Services.Managers
{
    public class CartManager : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Cart?> GetCartByUserIdAsync(int userId)
        {
            return await _unitOfWork.Carts.Query()
                .Include(c => c.CartItems!)
                    .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Cart> CreateCartForUserAsync(int userId)
        {
            var cart = new Cart { UserId = userId };
            await _unitOfWork.Carts.AddAsync(cart);
            await _unitOfWork.SaveAsync();
            return cart;
        }

        public async Task AddToCartAsync(int cartId, int productId, int quantity, decimal price)
        {
            var cartItem = await _unitOfWork.CartItems.GetAsync(ci => ci.CartId == cartId && ci.ProductId == productId);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
                _unitOfWork.CartItems.Update(cartItem);
            }
            else
            {
                cartItem = new CartItem
                {
                    CartId = cartId,
                    ProductId = productId,
                    Quantity = quantity
                };
                await _unitOfWork.CartItems.AddAsync(cartItem);
            }
            await _unitOfWork.SaveAsync();
        }

        public async Task RemoveFromCartAsync(int cartItemId)
        {
            var cartItem = await _unitOfWork.CartItems.GetByIdAsync(cartItemId);
            if (cartItem != null)
            {
                _unitOfWork.CartItems.Remove(cartItem);
                await _unitOfWork.SaveAsync();
            }
        }

        public async Task ClearCartAsync(int cartId)
        {
            var cartItems = await _unitOfWork.CartItems.GetAllAsync(ci => ci.CartId == cartId);
            foreach(var item in cartItems)
            {
                _unitOfWork.CartItems.Remove(item);
            }
            await _unitOfWork.SaveAsync();
        }
    }
}
