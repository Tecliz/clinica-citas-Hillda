using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Models;

namespace ClinicaElBuenPastor.Api.Services;

public interface IMedicoService
{
	List<Medico> Listar();
	Medico Obtener(int id);
	Medico Crear(MedicoDto dto);
	Medico Actualizar(int id, MedicoDto dto);
	void Eliminar(int id);
}
