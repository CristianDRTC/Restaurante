namespace Restaurante.Models;

/// <summary>
/// Datos del usuario que se muestran en el panel de administrador.
/// No incluye la contraseña encriptada.
/// </summary>
public class UsuarioResumen
{
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public bool Activo { get; set; }
}
