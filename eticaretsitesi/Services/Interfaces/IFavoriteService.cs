using eticaretsitesi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eticaretsitesi.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task<IEnumerable<Product>> GetUserFavoritesAsync(int userId);
        Task<bool> ToggleFavoriteAsync(int userId, int productId);
        Task<bool> IsFavoriteAsync(int userId, int productId);
        Task<IEnumerable<int>> GetUserFavoriteProductIdsAsync(int userId);
    }
}
