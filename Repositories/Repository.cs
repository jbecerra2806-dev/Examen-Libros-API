using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using BackendLibrosApi.Data;

namespace BackendLibrosApi.Repositories
{
    /**
     * Implementación Repositorio.
     * reutilizar la lógica de base de datos para cualquier entidad.
     */
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();

        public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) => 
            await _dbSet.Where(predicate).ToListAsync();

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

        // Permite construir consultas complejas (como búsqueda y paginación) antes de ejecutarlas
        public IQueryable<T> GetQueryable() => _dbSet.AsNoTracking();

        public void Update(T entity) => _dbSet.Update(entity);

        public void Remove(T entity) => _dbSet.Remove(entity);
    }
}
