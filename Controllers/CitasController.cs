using BarberiaApp.Data;
using BarberiaApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BarberiaApp.Controllers;

// Todos los roles entran. El Barbero solo ve y atiende SUS citas.
[Authorize]
public class CitasController : BaseController
{
    private static readonly string[] Estados = { "Pendiente", "Completada", "Cancelada" };

    private readonly AppDbContext _db;
    public CitasController(AppDbContext db) => _db = db;

    private void CargarListas()
    {
        ViewBag.Clientes = new SelectList(_db.ListarClientes(), "Id", "Nombre");
        ViewBag.Barberos = new SelectList(
            _db.ListarUsuarios().Where(u => u.RolNombre == Perfiles.Barbero && u.Activo), "Id", "NombreCompleto");
        ViewBag.Servicios = new SelectList(_db.ListarServicios().Where(s => s.Activo), "Id", "Nombre");
        ViewBag.Estados = new SelectList(Estados);
    }

    // LEER
    public IActionResult Index(string? estado, DateTime? fecha)
    {
        int barberoId = User.IsInRole(Perfiles.Barbero) ? UsuarioActualId : 0;
        var lista = _db.ListarCitas(barberoId).AsEnumerable();
        if (!string.IsNullOrEmpty(estado)) lista = lista.Where(c => c.Estado == estado);
        if (fecha.HasValue) lista = lista.Where(c => c.FechaHora.Date == fecha.Value.Date);

        ViewBag.Estado = estado;
        ViewBag.Fecha = fecha?.ToString("yyyy-MM-dd");
        ViewBag.Estados = Estados;
        return View(lista.ToList());
    }

    // CREAR
    [Authorize(Roles = Perfiles.AdminRecepcion)]
    public IActionResult Crear()
    {
        CargarListas();
        return View("Formulario", new Cita { FechaHora = DateTime.Today.AddDays(1).AddHours(9) });
    }

    [HttpPost, Authorize(Roles = Perfiles.AdminRecepcion)]
    public IActionResult Crear(Cita c)
    {
        if (c.FechaHora < DateTime.Now.AddMinutes(-5))
            ModelState.AddModelError(nameof(c.FechaHora), "La fecha y hora no pueden estar en el pasado");
        if (!ModelState.IsValid) { CargarListas(); return View("Formulario", c); }

        try
        {
            _db.CrearCita(c);
            TempData["Ok"] = "Cita registrada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", Mensaje(ex));
            CargarListas();
            return View("Formulario", c);
        }
    }

    // ACTUALIZAR
    [Authorize(Roles = Perfiles.AdminRecepcion)]
    public IActionResult Actualizar(int id)
    {
        var c = _db.ObtenerCita(id);
        if (c == null) return NotFound();
        CargarListas();
        return View("Formulario", c);
    }

    [HttpPost, Authorize(Roles = Perfiles.AdminRecepcion)]
    public IActionResult Actualizar(Cita c)
    {
        if (!Estados.Contains(c.Estado)) ModelState.AddModelError(nameof(c.Estado), "Estado no válido");
        if (!ModelState.IsValid) { CargarListas(); return View("Formulario", c); }

        try
        {
            _db.ActualizarCita(c);
            TempData["Ok"] = "Cita actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", Mensaje(ex));
            CargarListas();
            return View("Formulario", c);
        }
    }

    // MARCAR COMO COMPLETADA / CANCELADA (también lo puede hacer el barbero dueño de la cita)
    [HttpPost]
    public IActionResult CambiarEstado(int id, string estado)
    {
        if (!Estados.Contains(estado)) return BadRequest();
        var cita = _db.ObtenerCita(id);
        if (cita == null) return NotFound();
        if (User.IsInRole(Perfiles.Barbero) && cita.BarberoId != UsuarioActualId) return Forbid();

        _db.CambiarEstadoCita(id, estado);
        TempData["Ok"] = $"Cita marcada como {estado}.";
        return RedirectToAction(nameof(Index));
    }

    // ELIMINAR
    [HttpPost, Authorize(Roles = Perfiles.AdminRecepcion)]
    public IActionResult Eliminar(int id)
    {
        _db.EliminarCita(id);
        TempData["Ok"] = "Cita eliminada.";
        return RedirectToAction(nameof(Index));
    }
}
