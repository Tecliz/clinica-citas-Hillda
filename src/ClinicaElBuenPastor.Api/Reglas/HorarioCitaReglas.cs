using ClinicaElBuenPastor.Api.Exceptions;
using ClinicaElBuenPastor.Api.Models;

namespace ClinicaElBuenPastor.Api.Reglas;

internal static class HorarioCitaReglas
{
    private const int AnticipacionMinimaMin = 30;
    private const int AnticipacionCancelacionHoras = 2;
    internal const int DuracionMinutos = 30;

    // La API usa fechas locales de Perú (UTC-5), sin sufijo de zona en el JSON.
    internal static DateTime AhoraLima() =>
        DateTime.SpecifyKind(DateTime.UtcNow.AddHours(-5), DateTimeKind.Unspecified);

    internal static void ValidarFecha(DateTime fecha)
    {
        if (fecha.Kind != DateTimeKind.Unspecified)
            throw new BusinessRuleException("La fecha debe enviarse en hora local de Perú, sin zona horaria.");

        if (fecha < AhoraLima().AddMinutes(AnticipacionMinimaMin))
            throw new BusinessRuleException(
                $"La cita requiere al menos {AnticipacionMinimaMin} minutos de anticipación.");

        // Comparar el inicio con la última hora válida evita cruces de medianoche.
        if (fecha.TimeOfDay < TimeSpan.FromHours(8) ||
            fecha.TimeOfDay > TimeSpan.FromHours(18) - TimeSpan.FromMinutes(DuracionMinutos))
            throw new BusinessRuleException("La clínica atiende de 08:00 a 18:00.");
    }

    internal static void ValidarCancelacion(Cita cita)
    {
        if (cita.FechaHora - AhoraLima() < TimeSpan.FromHours(AnticipacionCancelacionHoras))
            throw new BusinessRuleException(
                $"Solo se puede cancelar con {AnticipacionCancelacionHoras} horas de anticipación.");
    }
}
