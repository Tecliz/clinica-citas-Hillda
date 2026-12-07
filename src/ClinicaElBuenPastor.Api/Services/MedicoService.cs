using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Exceptions;
using ClinicaElBuenPastor.Api.Models;

namespace ClinicaElBuenPastor.Api.Services;

public class MedicoService(AlmacenEnMemoria almacen) : IMedicoService
{
    public List<Medico> Listar()
    {
        lock (almacen.Sincronizacion)
            return almacen.Medicos.ToList();
    }

    public Medico Obtener(int id)
    {
        lock (almacen.Sincronizacion)
            return almacen.Medicos.FirstOrDefault(m => m.Id == id)
                ?? throw new NotFoundException($"No existe el médico {id}.");
    }

    public Medico Crear(MedicoDto dto)
    {
        lock (almacen.Sincronizacion)
        {
            var m = new Medico
            {
                Id = almacen.SiguienteMedicoId++, Nombre = dto.Nombre, Especialidad = dto.Especialidad
            };
            almacen.Medicos.Add(m);
            return m;
        }
    }

    public Medico Actualizar(int id, MedicoDto dto)
    {
        lock (almacen.Sincronizacion)
        {
            var m = Obtener(id);
            m.Nombre = dto.Nombre;
            m.Especialidad = dto.Especialidad;
            return m;
        }
    }

    public void Eliminar(int id)
    {
        lock (almacen.Sincronizacion)
        {
            var m = Obtener(id);
            // Se protege el historial de citas del médico.
            if (almacen.Citas.Any(c => c.MedicoId == id))
                throw new ConflictException("No se puede eliminar un médico con citas registradas.");
            almacen.Medicos.Remove(m);
        }
    }
}
