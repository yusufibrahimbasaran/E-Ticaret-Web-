using System;
using System.Threading.Tasks;

namespace eticaretsitesi.Data.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // İlgili modellere ait genel repository çağrıları
        IGenericRepository<Models.Product> Products { get; }
        IGenericRepository<Models.Category> Categories { get; }
        IGenericRepository<Models.Brand> Brands { get; }
        IGenericRepository<Models.Cart> Carts { get; }
        IGenericRepository<Models.CartItem> CartItems { get; }
        IGenericRepository<Models.Order> Orders { get; }
        IGenericRepository<Models.OrderItem> OrderItems { get; }
        IGenericRepository<Models.User> Users { get; }
        IGenericRepository<Models.Role> Roles { get; }
        IGenericRepository<Models.Account> Accounts { get; }
        IGenericRepository<Models.Favorite> Favorites { get; }

        // Veritabanı Değişikliklerini Kaydetme Metodu
        Task<int> SaveAsync();
    }
}
