using Microsoft.EntityFrameworkCore;
using _20251900129_AngelaBaires_WebApiLibros.Domain.Entities;

namespace _20251900129_AngelaBaires_WebApiLibros.Infrastructure.Context
{
    public class LibreriaDbContext : DbContext
    {
        public LibreriaDbContext(DbContextOptions<LibreriaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Libro> Libros { get; set; }

        public DbSet<Categoria> Categorias { get; set; }
    }
}