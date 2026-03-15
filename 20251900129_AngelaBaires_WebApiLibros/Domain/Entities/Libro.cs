namespace _20251900129_AngelaBaires_WebApiLibros.Domain.Entities
{
    public class Libro
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public int CategoriaId { get; set; }

        public bool Activo { get; set; }
    }
}