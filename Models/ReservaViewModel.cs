using System.ComponentModel.DataAnnotations;

namespace Restaurante.Models;

public class ReservaViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Elige una mesa.")]
    public int IdMesa { get; set; }

    [Required(ErrorMessage = "Escribe tu documento.")]
    [StringLength(20)]
    public string Documento { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe tus nombres.")]
    [StringLength(80)]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe tus apellidos.")]
    [StringLength(80)]
    public string Apellidos { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe un teléfono de contacto.")]
    [Phone(ErrorMessage = "Escribe un teléfono válido.")]
    [StringLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Escribe un correo válido.")]
    [StringLength(100)]
    public string? Correo { get; set; }

    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [DataType(DataType.Time)]
    public TimeSpan Hora { get; set; } = new(19, 0, 0);

    [Range(1, 20, ErrorMessage = "La cantidad debe estar entre 1 y 20.")]
    public int Personas { get; set; } = 2;

    [StringLength(300)]
    public string? Nota { get; set; }
}