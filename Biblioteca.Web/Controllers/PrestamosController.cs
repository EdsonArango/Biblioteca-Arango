using Biblioteca.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers;

public class PrestamosController(IBibliotecaServicio servicio) : Controller
{
    public IActionResult Index() => View(servicio.ListarPrestamos());

    public IActionResult Crear()
    {
        ViewBag.Libros = servicio.ListarLibros();
        return View();
    }

    [HttpPost]
    public IActionResult Crear(int libroId, string lector, int diasPlazo)
    {
        try
        {
            servicio.RegistrarPrestamo(libroId, lector, diasPlazo);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            ViewBag.Libros = servicio.ListarLibros();
            return View();
        }
    }

    [HttpPost]
    public IActionResult Devolver(int id, DateTime? fechaDevolucion)
    {
        try
        {
            servicio.RegistrarDevolucion(id, fechaDevolucion);
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
