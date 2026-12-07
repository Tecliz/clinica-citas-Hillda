using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Models;

namespace ClinicaElBuenPastor.Api.Services;

public interface ICitaService
{
	List<Cita> Listar(EstadoCitaEnum? estado, int? medicoId);
	Cita Obtener(int id);
	Cita Crear(CitaCrearDto dto);
	Cita Reprogramar(int id, DateTime nuevaFecha);
	Cita Confirmar(int id);
	Cita Atender(int id);
	Cita Cancelar(int id);
}
