using BackendLibrosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendLibrosApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        //comunicacion entre la aplicacion y la bd. herda conexion de dbContext 
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Libro> Libros { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
