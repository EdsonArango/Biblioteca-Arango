using Biblioteca.Web.Models;

namespace Biblioteca.Web.Services;

public interface IBibliotecaServicio
{
    IReadOnlyList<Libro> ListarLibros();
    Libro RegistrarLibro(Libro libro);
    IReadOnlyList<Prestamo> ListarPrestamos();
    Prestamo RegistrarPrestamo(int libroId, string lector, int diasPlazo, DateTime? fechaActual = null);
    Prestamo RegistrarDevolucion(int prestamoId, DateTime? fechaDevolucion = null);
    decimal CalcularMulta(DateTime fechaLimite, DateTime fechaDevolucion);
}
