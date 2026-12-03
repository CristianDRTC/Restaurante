namespace Restaurante.Models;

/// <summary>
/// Resultado simple que devuelven los procedimientos almacenados.
/// Exito indica si la operación funcionó y Mensaje es el texto para mostrar.
/// </summary>
public class ResultadoOperacion
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = string.Empty;
}
