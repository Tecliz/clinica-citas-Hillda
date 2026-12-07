using ClinicaElBuenPastor.Api.Models;

namespace ClinicaElBuenPastor.Api.Services;

// Un almacén común permite mantener las relaciones y sincronizar las operaciones.
public class AlmacenEnMemoria
{
    internal object Sincronizacion { get; } = new();
    internal List<Paciente> Pacientes { get; } = [];
    internal List<Medico> Medicos { get; } = [];
    internal List<Cita> Citas { get; } = [];

    internal int SiguientePacienteId = 3;
    internal int SiguienteMedicoId = 3;
    internal int SiguienteCitaId = 3;

    public AlmacenEnMemoria() => DatosPrueba.Cargar(this);
}
