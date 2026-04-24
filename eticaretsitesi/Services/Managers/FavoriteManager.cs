using eticaretsitesi.Data.Repositories.Interfaces;
using eticaretsitesi.Models;
using eticaretsitesi.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eticaretsitesi.Services.Managers
{
    public class FavoriteManager : IFavoriteService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FavoriteManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Product>> GetUserFavoritesAsync(int userId)
        {
            var favorites = await _unitOfWork.Favorites.GetAllAsync(
                f => f.UserId == userId,
                f => f.Product,
                f => f.Product.Category,
                f => f.Product.Brand,
                f => f.Product.ProductImages
            );

            return favorites.Select(f => f.Product!).Where(p => p != null);
        }

        public async Task<IEnumerable<int>> GetUserFavoriteProductIdsAsync(int userId)
        {
            var favorites = await _unitOfWork.Favorites.GetAllAsync(f => f.UserId == userId);
            return favorites.Select(f => f.ProductId);
        }

        public async Task<bool> IsFavoriteAsync(int userId, int productId)
        {
            var favorite = await _unitOfWork.Favorites.GetAsync(f => f.UserId == userId && f.ProductId == productId);
            return favorite != null;
        }

        public async Task<bool> ToggleFavoriteAsync(int userId, int productId)
        {
            var favorite = await _unitOfWork.Favorites.GetAsync(f => f.UserId == userId && f.ProductId == productId);

            if (favorite != null)
            {
                _unitOfWork.Favorites.Remove(favorite);
                await _unitOfWork.SaveAsync();
                return false; // Çıkarıldı
            }
            else
            {
                var newFavorite = new Favorite
                {
                    UserId = userId,
                    ProductId = productId
                };
                await _unitOfWork.Favorites.AddAsync(newFavorite);
                await _unitOfWork.SaveAsync();
                return true; // Eklendi
            }
        }
    }
}
