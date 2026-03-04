using _20251900129_AngelaBaires_WebApiLibros.Domain.Entities;

namespace _20251900129_AngelaBaires_WebApiLibros.Domain.Services
{
    public class LibroDomainService
    {
        public void Validar(Libro libro)
        {
            if (string.IsNullOrWhiteSpace(libro.Titulo))
                throw new Exception("El titulo del libro es obligatorio.");

            if (string.IsNullOrWhiteSpace(libro.Autor))
                throw new Exception("El autor es obligatorio.");

            if (libro.AnioPublicacion <= 0)
                throw new Exception("El año de publicación no es válido.");
        }
    }
}