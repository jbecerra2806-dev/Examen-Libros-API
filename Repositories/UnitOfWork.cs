using BackendLibrosApi.Data;

namespace BackendLibrosApi.Repositories
{
    /**
     * Implementación del patrón Unit of Work (Unidad de Trabajo)- gestor transacciones
     * Asegura que todas las operaciones de base de datos se confirmen en una sola transacción.
     */
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly Dictionary<Type, object> _repositories = new();

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        // Genera o recupera un repositorio específico para una entidad (Libro)
        public IRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T);
            if (!_repositories.ContainsKey(type))
            {
                var repositoryInstance = new Repository<T>(_context);
                _repositories.Add(type, repositoryInstance);
            }
            return (IRepository<T>)_repositories[type];
        }

        // Confirma todos los cambios pendientes en la base de datos de forma atómica
        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}
