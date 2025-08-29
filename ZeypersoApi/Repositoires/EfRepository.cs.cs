using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using ZeypersoApi.Data;

namespace ZeypersoApi.Repositories
{
    public class EfRepository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _db;
        protected readonly DbSet<T> _set;

        public EfRepository(ApplicationDbContext db)
        {
            _db = db;
            _set = _db.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id)
            => await _set.FindAsync(id);

        public async Task<List<T>> GetAllAsync()
            => await _set.AsNoTracking().ToListAsync();

        public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
            => await _set.AsNoTracking().Where(predicate).ToListAsync();

        public async Task<T> AddAsync(T entity)
        {
            await _set.AddAsync(entity);   
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(T entity)
        {
            _set.Update(entity);           
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            _set.Remove(entity);           
            await _db.SaveChangesAsync();
        }
    }
}
