using BarberiaApp.Data;
using BarberiaApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaApp.Controllers;

// Ver la lista: Administrador y Recepcionista. Crear/editar/eliminar: solo Administrador.
[Authorize(Roles = Perfiles.AdminRecepcion)]
public class ServiciosController : BaseController
{
    private readonly AppDbContext _db;
    public ServiciosController(AppDbContext db) => _db = db;

    // LEER
    public IActionResult Index() => View(_db.ListarServicios());

    // CREAR
    [Authorize(Roles = Perfiles.Admin)]
    public IActionResult Crear() => View("Formulario", new Servicio());

    [HttpPost, Authorize(Roles = Perfiles.Admin)]
    public IActionResult Crear(Servicio s)
    {
        if (!ModelState.IsValid) return View("Formulario", s);
        try
        {
            _db.CrearServicio(s);
            TempData["Ok"] = "Servicio creado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", Mensaje(ex));
            return View("Formulario", s);
        }
    }

    // ACTUALIZAR
    [Authorize(Roles = Perfiles.Admin)]
    public IActionResult Actualizar(int id)
    {
        var s = _db.ObtenerServicio(id);
        return s == null ? NotFound() : View("Formulario", s);
    }

    [HttpPost, Authorize(Roles = Perfiles.Admin)]
    public IActionResult Actualizar(Servicio s)
    {
        if (!ModelState.IsValid) return View("Formulario", s);
        try
        {
            _db.ActualizarServicio(s);
            TempData["Ok"] = "Servicio actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", Mensaje(ex));
            return View("Formulario", s);
        }
    }

    // ELIMINAR
    [HttpPost, Authorize(Roles = Perfiles.Admin)]
    public IActionResult Eliminar(int id)
    {
        try
        {
            _db.EliminarServicio(id);
            TempData["Ok"] = "Servicio eliminado.";
        }
        catch (Exception)
        {
            TempData["Error"] = "No se puede eliminar: el servicio tiene citas registradas. Márquelo como inactivo.";
        }
        return RedirectToAction(nameof(Index));
    }
}
