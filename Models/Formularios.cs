using System.ComponentModel.DataAnnotations;

namespace BarberiaApp.Models;

public class LoginVM
{
    [Required(ErrorMessage = "Escriba su usuario")]
    [Display(Name = "Usuario")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escriba su contraseña")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Clave { get; set; } = string.Empty;
}

public class UsuarioForm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
    [Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El usuario es obligatorio")]
    [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
    [RegularExpression(@"^[a-zA-Z0-9_.]+$", ErrorMessage = "Solo letras, números, punto y guion bajo")]
    [Display(Name = "Nombre de usuario")]
    public string NombreUsuario { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 6 y 50 caracteres")]
    [Display(Name = "Contraseña")]
    public string? Clave { get; set; }

    [Range(1, 3, ErrorMessage = "Seleccione un rol")]
    [Display(Name = "Rol")]
    public int RolId { get; set; }

    public bool Activo { get; set; } = true;
}
