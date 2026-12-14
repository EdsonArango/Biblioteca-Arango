using Biblioteca.Web.Models;
using Biblioteca.Web.Services;

namespace Biblioteca.Tests;

public class BibliotecaServicioTests
{
    private readonly BibliotecaServicio _servicio = new();

    [Fact]
    public void RegistrarLibro_Valido_GuardaCorrectamente()
    {
        var libro = _servicio.RegistrarLibro(new Libro { Titulo = "Cien años de soledad", Autor = "García Márquez", EjemplaresDisponibles = 5 });
        Assert.Equal(1, libro.Id);
        Assert.Single(_servicio.ListarLibros());
    }

    [Fact]
    public void RegistrarLibro_TituloRepetido_LanzaExcepcion()
    {
        _servicio.RegistrarLibro(new Libro { Titulo = "El Principito", Autor = "Saint-Exupéry", EjemplaresDisponibles = 3 });
        Assert.Throws<InvalidOperationException>(() =>
            _servicio.RegistrarLibro(new Libro { Titulo = "el principito", Autor = "Otro", EjemplaresDisponibles = 2 }));
    }

    [Fact]
    public void RegistrarLibro_EjemplaresMayorA50_LanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() =>
            _servicio.RegistrarLibro(new Libro { Titulo = "Libro X", Autor = "Autor X", EjemplaresDisponibles = 51 }));
    }

    [Fact]
    public void RegistrarPrestamo_Valido_DescuentaEjemplar()
    {
        var libro = _servicio.RegistrarLibro(new Libro { Titulo = "1984", Autor = "George Orwell", EjemplaresDisponibles = 2 });
        var prestamo = _servicio.RegistrarPrestamo(libro.Id, "Ana Pérez", 7);
        Assert.Equal(1, _servicio.ListarLibros().First().EjemplaresDisponibles);
        Assert.Equal("Activo", prestamo.Estado);
    }

    [Fact]
    public void RegistrarPrestamo_SinEjemplares_LanzaExcepcion()
    {
        var libro = _servicio.RegistrarLibro(new Libro { Titulo = "Ficciones", Autor = "Borges", EjemplaresDisponibles = 1 });
        _servicio.RegistrarPrestamo(libro.Id, "Juan", 5);
        Assert.Throws<InvalidOperationException>(() => _servicio.RegistrarPrestamo(libro.Id, "María", 5));
    }

    [Fact]
    public void RegistrarPrestamo_Plazo15Dias_LanzaExcepcion()
    {
        var libro = _servicio.RegistrarLibro(new Libro { Titulo = "Rayuela", Autor = "Cortázar", EjemplaresDisponibles = 4 });
        Assert.Throws<ArgumentException>(() => _servicio.RegistrarPrestamo(libro.Id, "Luis", 15));
    }

    [Fact]
    public void RegistrarPrestamo_CuartoPrestamoActivo_LanzaExcepcion()
    {
        var libro = _servicio.RegistrarLibro(new Libro { Titulo = "La Odisea", Autor = "Homero", EjemplaresDisponibles = 10 });
        _servicio.RegistrarPrestamo(libro.Id, "Carlos", 5);
        _servicio.RegistrarPrestamo(libro.Id, "Carlos", 5);
        _servicio.RegistrarPrestamo(libro.Id, "Carlos", 5);
        Assert.Throws<InvalidOperationException>(() => _servicio.RegistrarPrestamo(libro.Id, "Carlos", 5));
    }

    [Fact]
    public void RegistrarDevolucion_ATiempo_RecuperaEjemplarSinMulta()
    {
        var libro = _servicio.RegistrarLibro(new Libro { Titulo = "Don Quijote", Autor = "Cervantes", EjemplaresDisponibles = 3 });
        var prestamo = _servicio.RegistrarPrestamo(libro.Id, "Sofía", 7, new DateTime(2026, 12, 1));
        var devuelto = _servicio.RegistrarDevolucion(prestamo.Id, new DateTime(2026, 12, 5));

        Assert.Equal("Devuelto", devuelto.Estado);
        Assert.Equal(3, _servicio.ListarLibros().First().EjemplaresDisponibles);
        Assert.Equal(0.00m, devuelto.Multa);
    }

    [Fact]
    public void CalcularMulta_ConRetraso_Cobra150PorDia()
    {
        var limite = new DateTime(2026, 12, 10);
        var devolucion = new DateTime(2026, 12, 14); // 4 días de retraso -> 4 * 1.50 = 6.00
        Assert.Equal(6.00m, _servicio.CalcularMulta(limite, devolucion));
    }

    [Fact]
    public void CalcularMulta_SinRetraso_DevuelveCero()
    {
        var limite = new DateTime(2026, 12, 10);
        Assert.Equal(0.00m, _servicio.CalcularMulta(limite, limite));
    }
}
