namespace Restaurante.Models;

/// <summary>
/// Relaciona cada plato con una imagen de la carpeta wwwroot/images.
/// Si un plato no tiene imagen propia, se usa una imagen general del restaurante.
/// </summary>
public static class ImagenesMenu
{
    public static string ParaProducto(string nombre)
    {
        if (nombre.Contains("Empanada", StringComparison.OrdinalIgnoreCase))
            return "plato-empanadas.jpg";

        if (nombre.Contains("Pechuga", StringComparison.OrdinalIgnoreCase) ||
            nombre.Contains("Pollo", StringComparison.OrdinalIgnoreCase))
            return "plato-pechuga.jpg";

        if (nombre.Contains("Lomo", StringComparison.OrdinalIgnoreCase) ||
            nombre.Contains("Carne", StringComparison.OrdinalIgnoreCase))
            return "plato-lomo.jpg";

        if (nombre.Contains("Limonada", StringComparison.OrdinalIgnoreCase) ||
            nombre.Contains("Jugo", StringComparison.OrdinalIgnoreCase) ||
            nombre.Contains("Bebida", StringComparison.OrdinalIgnoreCase))
            return "bebida-limonada.jpg";

        if (nombre.Contains("Costilla", StringComparison.OrdinalIgnoreCase) ||
            nombre.Contains("Parrilla", StringComparison.OrdinalIgnoreCase))
            return "parrilla.jpg";

        return "mesa-servida.jpg";
    }
}
