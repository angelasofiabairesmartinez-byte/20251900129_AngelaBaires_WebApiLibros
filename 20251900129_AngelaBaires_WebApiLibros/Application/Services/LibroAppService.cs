using _20251900129_AngelaBaires_WebApiLibros.Domain.Entities;
using _20251900129_AngelaBaires_WebApiLibros.Infrastructure.Context;

namespace _20251900129_AngelaBaires_WebApiLibros.Application.Services
{
    public class LibroAppService
    {
        private readonly LibreriaDbContext _context;

        public LibroAppService(LibreriaDbContext context)
        {
            _context = context;
        }

        public List<Libro> GetAll()
        {
            return _context.Libros.ToList();
        }

        public Libro GetById(int id)
        {
            return _context.Libros.FirstOrDefault(x => x.Id == id);
        }

        public Libro Add(Libro libro)
        {
            _context.Libros.Add(libro);
            _context.SaveChanges();
            return libro;
        }

        public Libro Update(Libro libro)
        {
            _context.Libros.Update(libro);
            _context.SaveChanges();
            return libro;
        }

        public bool Delete(int id)
        {
            var libro = _context.Libros.FirstOrDefault(x => x.Id == id);
            if (libro == null) return false;

            _context.Libros.Remove(libro);
            _context.SaveChanges();
            return true;
        }
    }
}