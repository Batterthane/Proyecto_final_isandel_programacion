namespace BarberiaApp.Models;

/// <summary>Nombres de los roles (deben coincidir con la tabla Roles).</summary>
public static class Perfiles
{
    public const string Admin = "Administrador";
    public const string Recepcion = "Recepcionista";
    public const string Barbero = "Barbero";
    public const string AdminRecepcion = Admin + "," + Recepcion;
}
