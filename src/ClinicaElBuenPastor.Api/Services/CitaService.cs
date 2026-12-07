using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Exceptions;
using ClinicaElBuenPastor.Api.Models;
using ClinicaElBuenPastor.Api.Reglas;

namespace ClinicaElBuenPastor.Api.Services;

public class CitaService(AlmacenEnMemoria almacen, IPacienteService pacientes, IMedicoService medicos) : ICitaService
{
    public List<Cita> Listar(EstadoCitaEnum? estado, int? medicoId)
    {
        lock (almacen.Sincronizacion)
            return almacen.Citas
                .Where(c => estado is null || c.Estado == estado)
                .Where(c => medicoId is null || c.MedicoId == medicoId)
                .OrderBy(c => c.FechaHora)
                .ToList();
    }

    public Cita Obtener(int id)
    {
        lock (almacen.Sincronizacion)
            return almacen.Citas.FirstOrDefault(c => c.Id == id)
                ?? throw new NotFoundException($"No existe la cita {id}.");
    }

    public Cita Crear(CitaCrearDto dto)
    {
        lock (almacen.Sincronizacion)
        {
            pacientes.Obtener(dto.PacienteId);
            medicos.Obtener(dto.MedicoId);

            // El DTO exige la fecha; ApiController rechaza datos inválidos antes de llegar aquí.
            var fecha = dto.FechaHora!.Value;
            HorarioCitaReglas.ValidarFecha(fecha);
            SolapamientoCitaReglas.Validar(almacen.Citas, fecha, dto.MedicoId, dto.PacienteId);

            var cita = new Cita
            {
                Id = almacen.SiguienteCitaId++,
                PacienteId = dto.PacienteId,
                MedicoId = dto.MedicoId,
                FechaHora = fecha,
                Motivo = dto.Motivo,
                DuracionMinutos = HorarioCitaReglas.DuracionMinutos
            };
            almacen.Citas.Add(cita);
            return cita;
        }
    }

    public Cita Reprogramar(int id, DateTime nuevaFecha)
    {
        lock (almacen.Sincronizacion)
        {
            var cita = Obtener(id);
            EstadoCitaReglas.ValidarNoTerminal(cita);
            HorarioCitaReglas.ValidarFecha(nuevaFecha);
            SolapamientoCitaReglas.Validar(almacen.Citas, nuevaFecha, cita.MedicoId, cita.PacienteId, cita.Id);

            cita.FechaHora = nuevaFecha;
            // Al cambiar el horario, la cita debe confirmarse nuevamente.
            cita.Estado = EstadoCitaEnum.Pendiente;
            return cita;
        }
    }

    public Cita Confirmar(int id)
    {
        lock (almacen.Sincronizacion)
        {
            var cita = Obtener(id);
            EstadoCitaReglas.ValidarConfirmacion(cita);
            cita.Estado = EstadoCitaEnum.Confirmada;
            return cita;
        }
    }

    public Cita Atender(int id)
    {
        lock (almacen.Sincronizacion)
        {
            var cita = Obtener(id);
            EstadoCitaReglas.ValidarAtencion(cita);
            cita.Estado = EstadoCitaEnum.Atendida;
            return cita;
        }
    }

    public Cita Cancelar(int id)
    {
        lock (almacen.Sincronizacion)
        {
            var cita = Obtener(id);
            EstadoCitaReglas.ValidarNoTerminal(cita);
            HorarioCitaReglas.ValidarCancelacion(cita);
            cita.Estado = EstadoCitaEnum.Cancelada;
            return cita;
        }
    }
}
