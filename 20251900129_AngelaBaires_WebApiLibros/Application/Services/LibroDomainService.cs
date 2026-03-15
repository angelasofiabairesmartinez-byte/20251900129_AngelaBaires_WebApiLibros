using _20251900129_AngelaBaires_WebApiLibros.Domain.Entities;

namespace _20251900129_AngelaBaires_WebApiLibros.Domain.Services
{
    public class LibroDomainService
    {
        public bool ValidarLibro(Libro libro)
        {
            if (string.IsNullOrEmpty(libro.Nombre))
                return false;

            if (libro.CategoriaId <= 0)
                return false;

            return true;
        }
    }
}