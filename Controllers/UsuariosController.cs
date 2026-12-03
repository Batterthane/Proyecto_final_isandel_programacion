using BarberiaApp.Data;
using BarberiaApp.Models;
using BarberiaApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BarberiaApp.Controllers;

[Authorize(Roles = Perfiles.Admin)]
public class UsuariosController : BaseController
{
    private readonly AppDbContext _db;
    public UsuariosController(AppDbContext db) => _db = db;

    private void CargarRoles() => ViewBag.Roles = new SelectList(_db.ListarRoles(), "Id", "Nombre");

    // LEER
    public IActionResult Index() => View(_db.ListarUsuarios());

    // CREAR
    public IActionResult Crear()
    {
        CargarRoles();
        return View("Formulario", new UsuarioForm());
    }

    [HttpPost]
    public IActionResult Crear(UsuarioForm f)
    {
        if (string.IsNullOrWhiteSpace(f.Clave))
            ModelState.AddModelError(nameof(f.Clave), "La contraseña es obligatoria");
        if (!ModelState.IsValid) { CargarRoles(); return View("Formulario", f); }

        try
        {
            _db.CrearUsuario(f.NombreCompleto.Trim(), f.NombreUsuario.Trim(), PasswordHasher.Hash(f.Clave!), f.RolId);
            TempData["Ok"] = "Usuario creado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", Mensaje(ex));
            CargarRoles();
            return View("Formulario", f);
        }
    }

    // ACTUALIZAR
    public IActionResult Actualizar(int id)
    {
        var u = _db.ObtenerUsuario(id);
        if (u == null) return NotFound();
        CargarRoles();
        return View("Formulario", new UsuarioForm
        {
            Id = u.Id, NombreCompleto = u.NombreCompleto, NombreUsuario = u.NombreUsuario,
            RolId = u.RolId, Activo = u.Activo
        });
    }

    [HttpPost]
    public IActionResult Actualizar(UsuarioForm f)
    {
        // Evita que el administrador se bloquee a sí mismo
        if (f.Id == UsuarioActualId && (!f.Activo || f.RolId != 1))
            ModelState.AddModelError("", "No puede desactivarse ni quitarse el rol de Administrador a usted mismo.");
        if (!ModelState.IsValid) { CargarRoles(); return View("Formulario", f); }

        try
        {
            var hash = string.IsNullOrWhiteSpace(f.Clave) ? "" : PasswordHasher.Hash(f.Clave);
            _db.ActualizarUsuario(f.Id, f.NombreCompleto.Trim(), f.NombreUsuario.Trim(), f.RolId, f.Activo, hash);
            TempData["Ok"] = "Usuario actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", Mensaje(ex));
            CargarRoles();
            return View("Formulario", f);
        }
    }

    // ELIMINAR
    [HttpPost]
    public IActionResult Eliminar(int id)
    {
        if (id == UsuarioActualId)
        {
            TempData["Error"] = "No puede eliminar su propio usuario.";
            return RedirectToAction(nameof(Index));
        }
        try
        {
            _db.EliminarUsuario(id);
            TempData["Ok"] = "Usuario eliminado.";
        }
        catch (Exception)
        {
            TempData["Error"] = "No se puede eliminar: el usuario tiene citas asociadas. Desactívelo en su lugar.";
        }
        return RedirectToAction(nameof(Index));
    }
}
