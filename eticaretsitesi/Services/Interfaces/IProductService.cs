using eticaretsitesi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eticaretsitesi.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int categoryId);
        Task<IEnumerable<Product>> GetProductsByBrandIdAsync(int brandId);
        Task<IEnumerable<Product>> GetFilteredProductsAsync(int? categoryId, string? search, decimal? minPrice, decimal? maxPrice, string? sort);
        Task<Product> AddProductAsync(Product product);
        Task<Product> UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
    }
}
