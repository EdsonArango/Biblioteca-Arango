namespace Biblioteca.Web.Models
{
    public class Prestamo
    {
        public int Id { get; set; }
        public int LibroId { get; set; }
        public string TituloLibro { get; set; } = string.Empty;
        public string Lector { get; set; } = string.Empty;
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaLimite { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string Estado { get; set; } = "Activo"; // Activo o Devuelto
        public decimal Multa { get; set; }
    }
}
