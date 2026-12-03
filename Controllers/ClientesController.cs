using BarberiaApp.Data;
using BarberiaApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaApp.Controllers;

[Authorize(Roles = Perfiles.AdminRecepcion)]
public class ClientesController : BaseController
{
    private readonly AppDbContext _db;
    public ClientesController(AppDbContext db) => _db = db;

    // LEER (con búsqueda por nombre o teléfono)
    public IActionResult Index(string? q)
    {
        var lista = _db.ListarClientes().AsEnumerable();
        if (!string.IsNullOrWhiteSpace(q))
            lista = lista.Where(c => c.Nombre.Contains(q, StringComparison.OrdinalIgnoreCase)
                                  || (c.Telefono ?? "").Contains(q));
        ViewBag.Q = q;
        return View(lista.ToList());
    }

    // CREAR
    public IActionResult Crear() => View("Formulario", new Cliente());

    [HttpPost]
    public IActionResult Crear(Cliente c)
    {
        if (!ModelState.IsValid) return View("Formulario", c);
        try
        {
            _db.CrearCliente(c);
            TempData["Ok"] = "Cliente registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", Mensaje(ex));
            return View("Formulario", c);
        }
    }

    // ACTUALIZAR
    public IActionResult Actualizar(int id)
    {
        var c = _db.ObtenerCliente(id);
        return c == null ? NotFound() : View("Formulario", c);
    }

    [HttpPost]
    public IActionResult Actualizar(Cliente c)
    {
        if (!ModelState.IsValid) return View("Formulario", c);
        try
        {
            _db.ActualizarCliente(c);
            TempData["Ok"] = "Cliente actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", Mensaje(ex));
            return View("Formulario", c);
        }
    }

    // ELIMINAR
    [HttpPost]
    public IActionResult Eliminar(int id)
    {
        try
        {
            _db.EliminarCliente(id);
            TempData["Ok"] = "Cliente eliminado.";
        }
        catch (Exception)
        {
            TempData["Error"] = "No se puede eliminar: el cliente tiene citas registradas.";
        }
        return RedirectToAction(nameof(Index));
    }
}
