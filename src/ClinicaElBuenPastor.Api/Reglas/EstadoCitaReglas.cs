using ClinicaElBuenPastor.Api.Exceptions;
using ClinicaElBuenPastor.Api.Models;

namespace ClinicaElBuenPastor.Api.Reglas;

internal static class EstadoCitaReglas
{
    // Las citas atendidas o canceladas no admiten cambios.
    internal static void ValidarNoTerminal(Cita cita)
    {
        if (cita.Estado is EstadoCitaEnum.Atendida or EstadoCitaEnum.Cancelada)
            throw new BusinessRuleException($"La cita está {cita.Estado} y ya no admite cambios.");
    }

    internal static void ValidarConfirmacion(Cita cita)
    {
        if (cita.Estado != EstadoCitaEnum.Pendiente)
            throw new BusinessRuleException("Solo se puede confirmar una cita Pendiente.");
    }

    internal static void ValidarAtencion(Cita cita)
    {
        if (cita.Estado != EstadoCitaEnum.Confirmada)
            throw new BusinessRuleException("Solo se puede atender una cita Confirmada.");
    }
}
