using System.Security.Claims;
using BarberiaApp.Data;
using BarberiaApp.Models;
using BarberiaApp.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaApp.Controllers;

public class CuentaController : BaseController
{
    private readonly AppDbContext _db;
    public CuentaController(AppDbContext db) => _db = db;

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginVM());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginVM vm, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return View(vm);

        Usuario? u;
        try { u = _db.ObtenerUsuarioPorNombre(vm.NombreUsuario.Trim()); }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "No se pudo conectar con la base de datos: " + Mensaje(ex));
            return View(vm);
        }

        // Mismo mensaje para usuario inexistente, inactivo o clave mala (no revela cuál falló)
        if (u == null || !u.Activo || !PasswordHasher.Verificar(vm.Clave, u.ClaveHash))
        {
            ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
            return View(vm);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new(ClaimTypes.Name, u.NombreCompleto),
            new(ClaimTypes.Role, u.RolNombre)
        };
        var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidad));

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    public IActionResult AccesoDenegado() => View();
}
