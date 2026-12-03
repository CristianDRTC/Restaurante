using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurante.Models;

[Table("Reserva")]
public class Reserva
{
    [Key]
    public int IdReserva { get; set; }

    public int IdMesa { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? Correo { get; set; }
    public DateTime Fecha { get; set; }
    public TimeSpan Hora { get; set; }
    public int Personas { get; set; }
    public string? Nota { get; set; }
    public string Estado { get; set; } = "Pendiente";
    public int? IdCliente { get; set; }
    public DateTime FechaCreacion { get; set; }

    [ForeignKey(nameof(IdMesa))]
    public Mesa Mesa { get; set; } = null!;

    [ForeignKey(nameof(IdCliente))]
    public Cliente? Cliente { get; set; }
}