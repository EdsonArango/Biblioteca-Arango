using Biblioteca.Web.Models;

namespace Biblioteca.Web.Services;

public class BibliotecaServicio : IBibliotecaServicio
{
    private readonly List<Libro> _libros = [];
    private readonly List<Prestamo> _prestamos = [];
    private readonly object _candado = new();
    private int _siguienteLibroId = 1;
    private int _siguientePrestamoId = 1;

    public IReadOnlyList<Libro> ListarLibros()
    {
        lock (_candado) return _libros.OrderBy(l => l.Titulo).ToList();
    }

    public Libro RegistrarLibro(Libro libro)
    {
        if (string.IsNullOrWhiteSpace(libro.Titulo))
            throw new ArgumentException("El título es obligatorio.");
        if (string.IsNullOrWhiteSpace(libro.Autor))
            throw new ArgumentException("El autor es obligatorio.");
        if (libro.EjemplaresDisponibles < 1 || libro.EjemplaresDisponibles > 50)
            throw new ArgumentException("Los ejemplares disponibles deben estar entre 1 y 50.");

        lock (_candado)
        {
            var tituloLimpio = libro.Titulo.Trim();
            if (_libros.Any(l => l.Titulo.Equals(tituloLimpio, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Ya existe un libro titulado '{tituloLimpio}'.");

            libro.Id = _siguienteLibroId++;
            libro.Titulo = tituloLimpio;
            libro.Autor = libro.Autor.Trim();
            _libros.Add(libro);
            return libro;
        }
    }

    public IReadOnlyList<Prestamo> ListarPrestamos()
    {
        lock (_candado) return _prestamos.OrderByDescending(p => p.Id).ToList();
    }

    public Prestamo RegistrarPrestamo(int libroId, string lector, int diasPlazo, DateTime? fechaActual = null)
    {
        if (string.IsNullOrWhiteSpace(lector))
            throw new ArgumentException("El nombre del lector es obligatorio.");
        if (diasPlazo < 1 || diasPlazo > 14)
            throw new ArgumentException("El plazo de préstamo debe ser entre 1 y 14 días.");

        lock (_candado)
        {
            var libro = _libros.FirstOrDefault(l => l.Id == libroId)
                ?? throw new KeyNotFoundException("El libro seleccionado no existe.");

            if (libro.EjemplaresDisponibles <= 0)
                throw new InvalidOperationException("No hay ejemplares disponibles para este libro.");

            var lectorLimpio = lector.Trim();
            int activos = _prestamos.Count(p =>
                p.Lector.Equals(lectorLimpio, StringComparison.OrdinalIgnoreCase) && p.Estado == "Activo");

            if (activos >= 3)
                throw new InvalidOperationException("Un lector no puede tener más de 3 préstamos activos.");

            var inicio = (fechaActual ?? DateTime.Now).Date;
            libro.EjemplaresDisponibles--;

            var prestamo = new Prestamo
            {
                Id = _siguientePrestamoId++,
                LibroId = libro.Id,
                TituloLibro = libro.Titulo,
                Lector = lectorLimpio,
                FechaPrestamo = inicio,
                FechaLimite = inicio.AddDays(diasPlazo),
                Estado = "Activo",
                Multa = 0m
            };

            _prestamos.Add(prestamo);
            return prestamo;
        }
    }

    public Prestamo RegistrarDevolucion(int prestamoId, DateTime? fechaDevolucion = null)
    {
        lock (_candado)
        {
            var prestamo = _prestamos.FirstOrDefault(p => p.Id == prestamoId)
                ?? throw new KeyNotFoundException("El préstamo no existe.");

            if (prestamo.Estado == "Devuelto")
                throw new InvalidOperationException("Este préstamo ya fue devuelto.");

            var libro = _libros.First(l => l.Id == prestamo.LibroId);
            libro.EjemplaresDisponibles++;

            var fechaDev = (fechaDevolucion ?? DateTime.Now).Date;
            prestamo.FechaDevolucion = fechaDev;
            prestamo.Estado = "Devuelto";
            prestamo.Multa = CalcularMulta(prestamo.FechaLimite, fechaDev);

            return prestamo;
        }
    }

    public decimal CalcularMulta(DateTime fechaLimite, DateTime fechaDevolucion)
    {
        int diasRetraso = (fechaDevolucion.Date - fechaLimite.Date).Days;
        return diasRetraso > 0 ? diasRetraso * 1.50m : 0.00m;
    }
}
