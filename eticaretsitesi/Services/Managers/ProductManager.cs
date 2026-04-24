using eticaretsitesi.Data.Repositories.Interfaces;
using eticaretsitesi.Models;
using eticaretsitesi.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace eticaretsitesi.Services.Managers
{
    public class ProductManager : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _unitOfWork.Products.GetAllAsync(
                filter: null,
                p => p.Category,
                p => p.Brand,
                p => p.ProductImages
            );
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _unitOfWork.Products.GetAsync(
                p => p.Id == id,
                p => p.Category,
                p => p.Brand,
                p => p.ProductImages
            );
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int categoryId)
        {
            return await _unitOfWork.Products.GetAllAsync(
                p => p.CategoryId == categoryId,
                p => p.Category,
                p => p.Brand,
                p => p.ProductImages
            );
        }

        public async Task<IEnumerable<Product>> GetProductsByBrandIdAsync(int brandId)
        {
            return await _unitOfWork.Products.GetAllAsync(
                p => p.BrandId == brandId,
                p => p.Category,
                p => p.Brand,
                p => p.ProductImages
            );
        }

        public async Task<IEnumerable<Product>> GetFilteredProductsAsync(int? categoryId, string? search, decimal? minPrice, decimal? maxPrice, string? sort)
        {
            var query = _unitOfWork.Products.Query()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductImages)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.Name != null && p.Name.Contains(search));

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            // Sorting
            query = sort switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "newest" => query.OrderByDescending(p => p.Id), // Assuming ID correlates to newest for now
                _ => query.OrderByDescending(p => p.Id) // Default newest
            };

            return await query.ToListAsync();
        }

        public async Task<Product> AddProductAsync(Product product)
        {
            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveAsync();
            return product;
        }

        public async Task<Product> UpdateProductAsync(Product product)
        {
            _unitOfWork.Products.Update(product);
            await _unitOfWork.SaveAsync();
            return product;
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product != null)
            {
                _unitOfWork.Products.Remove(product);
                await _unitOfWork.SaveAsync();
            }
        }
    }
}
