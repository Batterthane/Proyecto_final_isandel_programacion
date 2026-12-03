using System.ComponentModel.DataAnnotations;

namespace BarberiaApp.Models;

public class Rol
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public class Usuario
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public string ClaveHash { get; set; } = string.Empty;
    public int RolId { get; set; }
    public string RolNombre { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [RegularExpression(@"^[0-9\-]*$", ErrorMessage = "El teléfono solo puede llevar números y guiones")]
    [StringLength(20, ErrorMessage = "El teléfono no puede pasar de 20 caracteres")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Correo no válido")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
    public string? Correo { get; set; }

    public DateTime FechaRegistro { get; set; }
}

public class Servicio
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [Range(1, 100000, ErrorMessage = "El precio debe ser mayor que 0")]
    public decimal Precio { get; set; }

    [Range(5, 480, ErrorMessage = "La duración debe estar entre 5 y 480 minutos")]
    public int DuracionMin { get; set; }

    public bool Activo { get; set; } = true;
}

public class Cita
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente")]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un barbero")]
    public int BarberoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un servicio")]
    public int ServicioId { get; set; }

    [Required(ErrorMessage = "La fecha y hora son obligatorias")]
    public DateTime FechaHora { get; set; }

    public string Estado { get; set; } = "Pendiente";

    public decimal Precio { get; set; }

    [StringLength(300, ErrorMessage = "Máximo 300 caracteres")]
    public string? Notas { get; set; }
}

/// <summary>Cita con los nombres ya unidos (para la lista).</summary>
public class CitaVista
{
    public int Id { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public string BarberoNombre { get; set; } = string.Empty;
    public string ServicioNombre { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int BarberoId { get; set; }
    public string? Notas { get; set; }
}

// ----- Resultados de los reportes -----
public class IngresoDia
{
    public DateTime Fecha { get; set; }
    public int TotalCitas { get; set; }
    public decimal Ingresos { get; set; }
}

public class ServicioPopular
{
    public string Servicio { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal Ingresos { get; set; }
}

public class RendimientoBarbero
{
    public string Barbero { get; set; } = string.Empty;
    public int CitasCompletadas { get; set; }
    public decimal Ingresos { get; set; }
}

public class ReporteVM
{
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public List<IngresoDia> IngresosPorDia { get; set; } = new();
    public List<ServicioPopular> Servicios { get; set; } = new();
    public List<RendimientoBarbero> Barberos { get; set; } = new();
}
