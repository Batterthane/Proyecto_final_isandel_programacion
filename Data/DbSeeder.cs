using BarberiaApp.Models;
using BarberiaApp.Services;

namespace BarberiaApp.Data;

/// <summary>
/// En el primer arranque crea los usuarios (con contraseña cifrada) y citas de demostración
/// para que los reportes tengan datos. Si la base ya tiene datos, no hace nada.
/// </summary>
public static class DbSeeder
{
    public static void Sembrar(AppDbContext db)
    {
        try
        {
            if (db.ListarUsuarios().Count == 0)
            {
                db.CrearUsuario("Administrador General", "admin", PasswordHasher.Hash("Admin123*"), 1);
                db.CrearUsuario("María Recepción", "recepcion", PasswordHasher.Hash("Recep123*"), 2);
                db.CrearUsuario("Carlos Barbero", "carlos", PasswordHasher.Hash("Barbero123*"), 3);
                db.CrearUsuario("Luis Barbero", "luis", PasswordHasher.Hash("Barbero123*"), 3);
                Console.WriteLine("Usuarios iniciales creados (admin / recepcion / carlos / luis).");
            }

            if (db.ListarCitas(0).Count == 0)
                SembrarCitas(db);
        }
        catch (Exception ex)
        {
            Console.WriteLine("AVISO: no se pudo preparar la base de datos. ¿Ejecutó Database/script.sql? ¿Es correcto el Server= de appsettings.json?");
            Console.WriteLine((ex.InnerException ?? ex).Message);
        }
    }

    private static void SembrarCitas(AppDbContext db)
    {
        var barberos = db.ListarUsuarios().Where(u => u.RolNombre == Perfiles.Barbero).ToList();
        var clientes = db.ListarClientes();
        var servicios = db.ListarServicios();
        if (barberos.Count < 2 || clientes.Count == 0 || servicios.Count == 0) return;

        // 24 citas pasadas (12 días, 2 por día, un barbero cada una: nunca se solapan)
        for (int i = 0; i < 24; i++)
        {
            var fecha = DateTime.Today.AddDays(-(i / 2 + 1)).AddHours(9 + (i % 2) * 3);
            db.CrearCita(new Cita
            {
                ClienteId = clientes[i % clientes.Count].Id,
                BarberoId = barberos[i % 2].Id,
                ServicioId = servicios[(i * 5) % servicios.Count].Id,
                FechaHora = fecha,
                Notas = "Cita de demostración"
            });
        }

        // 4 citas futuras pendientes
        for (int j = 0; j < 4; j++)
        {
            db.CrearCita(new Cita
            {
                ClienteId = clientes[j % clientes.Count].Id,
                BarberoId = barberos[j % 2].Id,
                ServicioId = servicios[j % servicios.Count].Id,
                FechaHora = DateTime.Today.AddDays(1 + j).AddHours(10),
                Notas = "Cita futura de demostración"
            });
        }

        // Las citas pasadas se marcan Completadas (una de cada seis, Cancelada)
        foreach (var c in db.ListarCitas(0).Where(c => c.FechaHora < DateTime.Now))
            db.CambiarEstadoCita(c.Id, c.Id % 6 == 0 ? "Cancelada" : "Completada");

        Console.WriteLine("Citas de demostración creadas.");
    }
}
