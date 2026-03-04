using System.Linq;
using _20251900129_AngelaBaires_WebApiLibros.Domain.Entities;

namespace _20251900129_AngelaBaires_WebApiLibros.Application.Services
{
    public class LibroAppService
    {
        private List<Libro> _libros;

        public LibroAppService()
        {
            _libros = new List<Libro>
            {
                new Libro { Id = 1, Titulo = "El duque y yo", Autor = "Julia Quinn", AnioPublicacion = 2000, Disponible = true },
                new Libro { Id = 2, Titulo = "El vizconde que me amo", Autor = "Julia Quinn", AnioPublicacion = 2000, Disponible = true },
                new Libro { Id = 3, Titulo = "Te doy mi corazon", Autor = "Julia Quinn", AnioPublicacion = 2001, Disponible = true },
                new Libro { Id = 4, Titulo = "Seduciendo a Mr. Bridgerton", Autor = "Julia Quinn", AnioPublicacion = 2002, Disponible = true },
                new Libro { Id = 5, Titulo = "A Sir Phillip, con amor", Autor = "Julia Quinn", AnioPublicacion = 2003, Disponible = true }
            };
        }

        public List<Libro> ObtenerTodos()
        {
            return _libros;
        }

        public Libro? ObtenerPorId(int id)
        {
            return _libros.FirstOrDefault(l => l.Id == id);
        }

        public void Agregar(Libro nuevoLibro)
        {
            nuevoLibro.Id = _libros.Max(l => l.Id) + 1;
            _libros.Add(nuevoLibro);
        }

        public void Modificar(int id, Libro libroActualizado)
        {
            var libro = _libros.FirstOrDefault(l => l.Id == id);

            if (libro == null)
                throw new Exception("Libro no encontrado.");

            libro.Titulo = libroActualizado.Titulo;
            libro.Autor = libroActualizado.Autor;
            libro.AnioPublicacion = libroActualizado.AnioPublicacion;
            libro.Disponible = libroActualizado.Disponible;
        }

        public void Eliminar(int id)
        {
            var libro = _libros.FirstOrDefault(l => l.Id == id);

            if (libro == null)
                throw new Exception("Libro no encontrado.");

            _libros.Remove(libro);
        }
    }
}