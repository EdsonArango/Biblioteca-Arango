using Biblioteca.Web.Models;
using Biblioteca.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers;

public class LibrosController(IBibliotecaServicio servicio) : Controller
{
    public IActionResult Index() => View(servicio.ListarLibros());

    public IActionResult Crear() => View();

    [HttpPost]
    public IActionResult Crear(Libro libro)
    {
        try
        {
            servicio.RegistrarLibro(libro);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View(libro);
        }
    }
}
