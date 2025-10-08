using MeteoriteTracker.Domain.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace MeteoriteTracker.Infrastructure.Persistence.Repository
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        protected readonly MeteoriteDbContext _context;

        public GenericRepository(MeteoriteDbContext context)
        {
            _context = context;
        }

        public async Task<T?> GetByIdAsync(string id) => await _context.Set<T>().FindAsync(id);

        public async Task<IEnumerable<T>> GetAllAsync() => await _context.Set<T>().ToListAsync();

        public async Task AddAsync(T entity) => await _context.Set<T>().AddAsync(entity);

        public void Update(T entity) => _context.Set<T>().Update(entity);

        public void Remove(T entity) => _context.Set<T>().Remove(entity);

        public async Task AddRangeAsync(IEnumerable<T> entities) => await _context.Set<T>().AddRangeAsync(entities);

        public void RemoveRange(IEnumerable<T> entities) => _context.Set<T>().RemoveRange(entities);
    }
}