using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace Restaurante.Data;

/// <summary>
/// Prepara la base de datos cuando la aplicación inicia:
/// 1. Crea la base de datos y las tablas si no existen.
/// 2. Crea o actualiza los procedimientos almacenados.
/// 3. Inserta los datos de ejemplo la primera vez.
/// </summary>
public static class BaseDatosPreparacion
{
    public static async Task PrepararAsync(RestauranteContext context)
    {
        // Crea la base de datos y las tablas a partir de los modelos (si aún no existen).
        await context.Database.EnsureCreatedAsync();

        var carpetaBase = Path.Combine(AppContext.BaseDirectory, "Database");
        if (!Directory.Exists(carpetaBase))
            carpetaBase = Path.Combine(Directory.GetCurrentDirectory(), "Database");

        var rutaEsquema = Path.Combine(carpetaBase, "Schema", "Reservas.sql");
        await EjecutarArchivoSqlAsync(context, rutaEsquema);

        var archivosProcedimientos = Path.Combine(carpetaBase, "Procedimientos");
        if (!Directory.Exists(archivosProcedimientos))
            throw new DirectoryNotFoundException("No se encontró Database/Procedimientos.");

        foreach (var ruta in Directory.GetFiles(archivosProcedimientos, "*.sql").OrderBy(ruta => ruta))
            await EjecutarArchivoSqlAsync(context, ruta);

        // Inserta mesas, carta y el usuario administrador inicial si hace falta.
        await DatosIniciales.AsegurarDatosBasicosAsync(context);
    }

    private static async Task EjecutarArchivoSqlAsync(RestauranteContext context, string ruta)
    {
        if (!File.Exists(ruta))
            throw new FileNotFoundException($"No se encontró el archivo SQL: {ruta}", ruta);

        var script = await File.ReadAllTextAsync(ruta);
        var bloques = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

        foreach (var bloque in bloques)
        {
            if (!string.IsNullOrWhiteSpace(bloque))
                await context.Database.ExecuteSqlRawAsync(bloque);
        }
    }
}
