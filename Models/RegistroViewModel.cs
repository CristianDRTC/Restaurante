using System.ComponentModel.DataAnnotations;

namespace Restaurante.Models;

/// <summary>
/// Datos del formulario de registro de nuevo usuario.
/// </summary>
public class RegistroViewModel
{
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 50 caracteres.")]
    [Display(Name = "Usuario")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "Debe tener al menos 4 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Clave { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirma tu contraseña.")]
    [DataType(DataType.Password)]
    [Compare("Clave", ErrorMessage = "Las contraseñas no coinciden.")]
    [Display(Name = "Confirmar contraseña")]
    public string ConfirmarClave { get; set; } = string.Empty;

    [Display(Name = "Tipo de cuenta")]
    public string Rol { get; set; } = "Usuario";

    [DataType(DataType.Password)]
    [Display(Name = "Código de administrador")]
    public string? CodigoAdmin { get; set; }
}
