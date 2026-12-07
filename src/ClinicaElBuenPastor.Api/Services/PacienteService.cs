using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Exceptions;
using ClinicaElBuenPastor.Api.Models;

namespace ClinicaElBuenPastor.Api.Services;

public class PacienteService(AlmacenEnMemoria almacen) : IPacienteService
{
    public List<Paciente> Listar()
    {
        lock (almacen.Sincronizacion)
            return almacen.Pacientes.ToList();
    }

    public Paciente Obtener(int id)
    {
        lock (almacen.Sincronizacion)
            return almacen.Pacientes.FirstOrDefault(p => p.Id == id)
                ?? throw new NotFoundException($"No existe el paciente {id}.");
    }

    public Paciente Crear(PacienteDto dto)
    {
        lock (almacen.Sincronizacion)
        {
            ValidarDocumento(dto.Documento);
            var p = new Paciente
            {
                Id = almacen.SiguientePacienteId++, Nombre = dto.Nombre,
                Documento = dto.Documento, Telefono = dto.Telefono
            };
            almacen.Pacientes.Add(p);
            return p;
        }
    }

    public Paciente Actualizar(int id, PacienteDto dto)
    {
        lock (almacen.Sincronizacion)
        {
            var p = Obtener(id);
            // Al actualizar, se excluye al propio paciente de la validación.
            ValidarDocumento(dto.Documento, id);
            p.Nombre = dto.Nombre;
            p.Documento = dto.Documento;
            p.Telefono = dto.Telefono;
            return p;
        }
    }

    public void Eliminar(int id)
    {
        lock (almacen.Sincronizacion)
        {
            var p = Obtener(id);
            if (almacen.Citas.Any(c => c.PacienteId == id))
                throw new ConflictException("No se puede eliminar un paciente con citas registradas.");
            almacen.Pacientes.Remove(p);
        }
    }

    private void ValidarDocumento(string documento, int? ignorarId = null)
    {
        if (almacen.Pacientes.Any(p => p.Id != ignorarId && p.Documento == documento))
            throw new ConflictException("Ya existe un paciente con ese documento.");
    }
}
