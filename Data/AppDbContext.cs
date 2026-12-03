using BarberiaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberiaApp.Data;

/// <summary>
/// Toda la comunicación con SQL Server pasa por aquí, usando SOLO procedimientos almacenados.
/// FromSqlInterpolated -> procedimientos que devuelven datos.
/// ExecuteSqlInterpolated -> procedimientos que solo hacen un cambio.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Son "formas" de resultados de procedimientos, no tablas administradas por EF
        mb.Entity<Rol>().HasNoKey();
        mb.Entity<Usuario>().HasNoKey();
        mb.Entity<Cliente>().HasNoKey();
        mb.Entity<Servicio>().HasNoKey();
        mb.Entity<Cita>().HasNoKey();
        mb.Entity<CitaVista>().HasNoKey();
        mb.Entity<IngresoDia>().HasNoKey();
        mb.Entity<ServicioPopular>().HasNoKey();
        mb.Entity<RendimientoBarbero>().HasNoKey();
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder cb)
    {
        cb.Properties<decimal>().HavePrecision(18, 2);
    }

    // ================= ROLES =================
    public List<Rol> ListarRoles() =>
        Set<Rol>().FromSqlInterpolated($"EXEC sp_Rol_Listar").ToList();

    // ================= USUARIOS =================
    public List<Usuario> ListarUsuarios() =>
        Set<Usuario>().FromSqlInterpolated($"EXEC sp_Usuario_Listar").ToList();

    public Usuario? ObtenerUsuario(int id) =>
        Set<Usuario>().FromSqlInterpolated($"EXEC sp_Usuario_Obtener {id}").AsEnumerable().FirstOrDefault();

    public Usuario? ObtenerUsuarioPorNombre(string nombreUsuario) =>
        Set<Usuario>().FromSqlInterpolated($"EXEC sp_Usuario_ObtenerPorNombre {nombreUsuario}").AsEnumerable().FirstOrDefault();

    public void CrearUsuario(string nombreCompleto, string nombreUsuario, string claveHash, int rolId) =>
        Database.ExecuteSqlInterpolated($"EXEC sp_Usuario_Crear {nombreCompleto}, {nombreUsuario}, {claveHash}, {rolId}");

    // claveHash vacío ("") = no cambiar la contraseña
    public void ActualizarUsuario(int id, string nombreCompleto, string nombreUsuario, int rolId, bool activo, string claveHash) =>
        Database.ExecuteSqlInterpolated($"EXEC sp_Usuario_Actualizar {id}, {nombreCompleto}, {nombreUsuario}, {rolId}, {activo}, {claveHash}");

    public void EliminarUsuario(int id) =>
        Database.ExecuteSqlInterpolated($"EXEC sp_Usuario_Eliminar {id}");

    // ================= CLIENTES =================
    public List<Cliente> ListarClientes() =>
        Set<Cliente>().FromSqlInterpolated($"EXEC sp_Cliente_Listar").ToList();

    public Cliente? ObtenerCliente(int id) =>
        Set<Cliente>().FromSqlInterpolated($"EXEC sp_Cliente_Obtener {id}").AsEnumerable().FirstOrDefault();

    public void CrearCliente(Cliente c)
    {
        var telefono = c.Telefono ?? "";
        var correo = c.Correo ?? "";
        Database.ExecuteSqlInterpolated($"EXEC sp_Cliente_Crear {c.Nombre}, {telefono}, {correo}");
    }

    public void ActualizarCliente(Cliente c)
    {
        var telefono = c.Telefono ?? "";
        var correo = c.Correo ?? "";
        Database.ExecuteSqlInterpolated($"EXEC sp_Cliente_Actualizar {c.Id}, {c.Nombre}, {telefono}, {correo}");
    }

    public void EliminarCliente(int id) =>
        Database.ExecuteSqlInterpolated($"EXEC sp_Cliente_Eliminar {id}");

    // ================= SERVICIOS =================
    public List<Servicio> ListarServicios() =>
        Set<Servicio>().FromSqlInterpolated($"EXEC sp_Servicio_Listar").ToList();

    public Servicio? ObtenerServicio(int id) =>
        Set<Servicio>().FromSqlInterpolated($"EXEC sp_Servicio_Obtener {id}").AsEnumerable().FirstOrDefault();

    public void CrearServicio(Servicio s) =>
        Database.ExecuteSqlInterpolated($"EXEC sp_Servicio_Crear {s.Nombre}, {s.Precio}, {s.DuracionMin}");

    public void ActualizarServicio(Servicio s) =>
        Database.ExecuteSqlInterpolated($"EXEC sp_Servicio_Actualizar {s.Id}, {s.Nombre}, {s.Precio}, {s.DuracionMin}, {s.Activo}");

    public void EliminarServicio(int id) =>
        Database.ExecuteSqlInterpolated($"EXEC sp_Servicio_Eliminar {id}");

    // ================= CITAS =================
    // barberoId = 0 -> todas las citas
    public List<CitaVista> ListarCitas(int barberoId) =>
        Set<CitaVista>().FromSqlInterpolated($"EXEC sp_Cita_Listar {barberoId}").ToList();

    public Cita? ObtenerCita(int id) =>
        Set<Cita>().FromSqlInterpolated($"EXEC sp_Cita_Obtener {id}").AsEnumerable().FirstOrDefault();

    public void CrearCita(Cita c)
    {
        var notas = c.Notas ?? "";
        Database.ExecuteSqlInterpolated($"EXEC sp_Cita_Crear {c.ClienteId}, {c.BarberoId}, {c.ServicioId}, {c.FechaHora}, {notas}");
    }

    public void ActualizarCita(Cita c)
    {
        var notas = c.Notas ?? "";
        Database.ExecuteSqlInterpolated($"EXEC sp_Cita_Actualizar {c.Id}, {c.ClienteId}, {c.BarberoId}, {c.ServicioId}, {c.FechaHora}, {c.Estado}, {notas}");
    }

    public void CambiarEstadoCita(int id, string estado) =>
        Database.ExecuteSqlInterpolated($"EXEC sp_Cita_CambiarEstado {id}, {estado}");

    public void EliminarCita(int id) =>
        Database.ExecuteSqlInterpolated($"EXEC sp_Cita_Eliminar {id}");

    // ================= REPORTES =================
    public List<IngresoDia> ReporteIngresosPorDia(DateTime desde, DateTime hasta) =>
        Set<IngresoDia>().FromSqlInterpolated($"EXEC sp_Reporte_IngresosPorDia {desde}, {hasta}").ToList();

    public List<ServicioPopular> ReporteServiciosPopulares(DateTime desde, DateTime hasta) =>
        Set<ServicioPopular>().FromSqlInterpolated($"EXEC sp_Reporte_ServiciosPopulares {desde}, {hasta}").ToList();

    public List<RendimientoBarbero> ReportePorBarbero(DateTime desde, DateTime hasta) =>
        Set<RendimientoBarbero>().FromSqlInterpolated($"EXEC sp_Reporte_PorBarbero {desde}, {hasta}").ToList();
}
