namespace _20251900129_AngelaBaires_WebApiLibros.Domain.Entities
{
    public class Categoria
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public bool Activo { get; set; }
    }
}