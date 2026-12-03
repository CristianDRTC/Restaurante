namespace Restaurante.Models;

/// <summary>
/// Datos que se muestran en la vista de Inicio y en el Panel de Administrador.
/// </summary>
public class RestaurantePanelViewModel
{
    public List<Mesa> Mesas { get; set; } = new();
    public List<Reserva> Reservas { get; set; } = new();
    public List<UsuarioResumen> Usuarios { get; set; } = new();
    public List<Categoria> Categorias { get; set; } = new();
    public List<Producto> Productos { get; set; } = new();
    public ReservaViewModel Reserva { get; set; } = new();
    public int TotalClientes { get; set; }
    public bool EstaAbierto { get; set; }
}
