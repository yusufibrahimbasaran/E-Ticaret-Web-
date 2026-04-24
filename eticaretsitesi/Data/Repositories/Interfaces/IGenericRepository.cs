using System.Linq.Expressions;

namespace eticaretsitesi.Data.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        // Temel veritabanı sorguları (Sorguyu execute etmez, IQueryable döner)
        IQueryable<T> Query();
        IQueryable<T> GetAll(Expression<Func<T, bool>>? filter = null, params Expression<Func<T, object>>[] includes);
        
        // Asenkron okuma işlemleri
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, params Expression<Func<T, object>>[] includes);
        Task<T?> GetAsync(Expression<Func<T, bool>> filter, params Expression<Func<T, object>>[] includes);
        Task<T?> GetByIdAsync(int id);
        
        // Ekleme, Güncelleme, Silme işlemleri
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
    }
}
