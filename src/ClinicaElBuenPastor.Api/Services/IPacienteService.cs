using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Models;

namespace ClinicaElBuenPastor.Api.Services;

public interface IPacienteService
{
	List<Paciente> Listar();
	Paciente Obtener(int id);
	Paciente Crear(PacienteDto dto);
	Paciente Actualizar(int id, PacienteDto dto);
	void Eliminar(int id);
}
