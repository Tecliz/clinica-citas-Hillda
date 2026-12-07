using ClinicaElBuenPastor.Api.Models;
using ClinicaElBuenPastor.Api.Reglas;

namespace ClinicaElBuenPastor.Api.Services;

internal static class DatosPrueba
{
    internal static void Cargar(AlmacenEnMemoria almacen)
    {
        almacen.Pacientes.AddRange([
            new Paciente { Id = 1, Nombre = "Ana Torres", Documento = "45678912", Telefono = "987654321" },
            new Paciente { Id = 2, Nombre = "Luis Rojas", Documento = "70123456", Telefono = "912345678" }
        ]);
        almacen.Medicos.AddRange([
            new Medico { Id = 1, Nombre = "Dr. Carlos Medina", Especialidad = "Medicina General" },
            new Medico { Id = 2, Nombre = "Dra. Rosa Quispe", Especialidad = "Pediatría" }
        ]);

        // Fechas dinámicas para que las citas siempre sean futuras al iniciar.
        var manana = HorarioCitaReglas.AhoraLima().Date.AddDays(1);
        almacen.Citas.AddRange([
            new Cita
            {
                Id = 1, PacienteId = 1, MedicoId = 1, FechaHora = manana.AddHours(9),
                Motivo = "Consulta general de control", Estado = EstadoCitaEnum.Pendiente
            },
            new Cita
            {
                Id = 2, PacienteId = 2, MedicoId = 2, FechaHora = manana.AddHours(10),
                Motivo = "Consulta de pediatría", Estado = EstadoCitaEnum.Confirmada
            }
        ]);
    }
}
