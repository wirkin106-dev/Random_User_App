namespace RandomUserApp.Models
{
    // Responsabilidad única: almacenar los datos de un usuario (Principio SRP)
    public class User
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public string Genero { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;
    }
}