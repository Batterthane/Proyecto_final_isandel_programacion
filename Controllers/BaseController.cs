using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaApp.Controllers;

public abstract class BaseController : Controller
{
    /// <summary>Id del usuario que inició sesión.</summary>
    protected int UsuarioActualId =>
        int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;

    /// <summary>Mensaje legible de una excepción (por ejemplo el RAISERROR de SQL Server).</summary>
    protected static string Mensaje(Exception ex) => (ex.InnerException ?? ex).Message;
}
