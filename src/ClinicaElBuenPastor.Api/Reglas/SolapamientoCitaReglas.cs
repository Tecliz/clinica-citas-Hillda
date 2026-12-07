using ClinicaElBuenPastor.Api.Exceptions;
using ClinicaElBuenPastor.Api.Models;

namespace ClinicaElBuenPastor.Api.Reglas;

internal static class SolapamientoCitaReglas
{
    internal static void Validar(IEnumerable<Cita> citas, DateTime inicio,
        int medicoId, int pacienteId, int? ignorarId = null)
    {
        var fin = inicio.AddMinutes(HorarioCitaReglas.DuracionMinutos);

        // Se ignoran las citas canceladas y la que se está reprogramando.
        // Se permiten citas consecutivas sin cruce de horarios.
        bool Choca(Cita cita) =>
            cita.Id != ignorarId &&
            cita.Estado != EstadoCitaEnum.Cancelada &&
            inicio < cita.FechaHora.AddMinutes(cita.DuracionMinutos) &&
            fin > cita.FechaHora;

        if (citas.Any(c => c.MedicoId == medicoId && Choca(c)))
            throw new ConflictException("El médico ya tiene una cita en ese horario.");

        if (citas.Any(c => c.PacienteId == pacienteId && Choca(c)))
            throw new ConflictException("El paciente ya tiene una cita en ese horario.");
    }
}
