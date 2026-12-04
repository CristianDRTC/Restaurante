namespace Restaurante.Services;

/// <summary>
/// Centraliza el horario real del restaurante y su zona horaria.
/// Colombia no utiliza horario de verano, por lo que siempre permanece en UTC-5.
/// </summary>
public static class HorarioRestaurante
{
    public static readonly TimeSpan HoraApertura = new(9, 0, 0);
    public static readonly TimeSpan HoraCierre = new(22, 0, 0);

    public static DateTime ObtenerHoraLocal()
    {
        var zonaColombia = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");
        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zonaColombia);
    }

    public static bool EstaAbierto(DateTime? hora = null)
    {
        var horaLocal = hora ?? ObtenerHoraLocal();
        var horaDelDia = horaLocal.TimeOfDay;

        // Abierto desde las 09:00:00 y cerrado exactamente desde las 22:00:00.
        return horaDelDia >= HoraApertura && horaDelDia < HoraCierre;
    }
}
