using BarberiaApp.Data;
using BarberiaApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaApp.Controllers;

[Authorize(Roles = Perfiles.Admin)]
public class ReportesController : BaseController
{
    private readonly AppDbContext _db;
    public ReportesController(AppDbContext db) => _db = db;

    public IActionResult Index(DateTime? desde, DateTime? hasta)
    {
        var d = (desde ?? DateTime.Today.AddDays(-30)).Date;
        var h = (hasta ?? DateTime.Today).Date;
        if (h < d) (d, h) = (h, d);

        var vm = new ReporteVM
        {
            Desde = d,
            Hasta = h,
            IngresosPorDia = _db.ReporteIngresosPorDia(d, h),
            Servicios = _db.ReporteServiciosPopulares(d, h),
            Barberos = _db.ReportePorBarbero(d, h)
        };
        return View(vm);
    }
}
