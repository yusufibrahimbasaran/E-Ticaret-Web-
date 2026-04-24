using eticaretsitesi.Data.Repositories.Interfaces;
using eticaretsitesi.Models;
using eticaretsitesi.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eticaretsitesi.Services.Managers
{
    public class BrandManager : IBrandService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BrandManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Brand>> GetAllBrandsAsync()
        {
            return await _unitOfWork.Brands.GetAllAsync();
        }

        public async Task<Brand?> GetBrandByIdAsync(int id)
        {
            return await _unitOfWork.Brands.GetByIdAsync(id);
        }

        public async Task<Brand> AddBrandAsync(Brand brand)
        {
            await _unitOfWork.Brands.AddAsync(brand);
            await _unitOfWork.SaveAsync();
            return brand;
        }

        public async Task<Brand> UpdateBrandAsync(Brand brand)
        {
            _unitOfWork.Brands.Update(brand);
            await _unitOfWork.SaveAsync();
            return brand;
        }

        public async Task DeleteBrandAsync(int id)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(id);
            if (brand != null)
            {
                _unitOfWork.Brands.Remove(brand);
                await _unitOfWork.SaveAsync();
            }
        }
    }
}
