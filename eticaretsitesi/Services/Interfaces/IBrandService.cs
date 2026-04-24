using eticaretsitesi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eticaretsitesi.Services.Interfaces
{
    public interface IBrandService
    {
        Task<IEnumerable<Brand>> GetAllBrandsAsync();
        Task<Brand?> GetBrandByIdAsync(int id);
        Task<Brand> AddBrandAsync(Brand brand);
        Task<Brand> UpdateBrandAsync(Brand brand);
        Task DeleteBrandAsync(int id);
    }
}
