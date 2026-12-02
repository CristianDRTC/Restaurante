using System.ComponentModel.DataAnnotations;

namespace Restaurante.Models;

/// <summary>
/// Datos del formulario de inicio de sesión.
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "Ingresa tu nombre de usuario.")]
    [StringLength(50)]
    [Display(Name = "Usuario")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresa tu contraseña.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Clave { get; set; } = string.Empty;
}
