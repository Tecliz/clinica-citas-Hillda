using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Models;
using ClinicaElBuenPastor.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaElBuenPastor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class CitasController(ICitaService service) : ControllerBase
{
    /// <summary>Lista citas con filtros opcionales.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<Cita>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<List<Cita>> Listar([FromQuery] EstadoCitaEnum? estado, [FromQuery] int? medicoId)
        => Ok(service.Listar(estado, medicoId));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Cita), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<Cita> Obtener(int id) => Ok(service.Obtener(id));

    /// <summary>Registra una nueva cita.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Cita), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<Cita> Crear(CitaCrearDto dto)
    {
        var cita = service.Crear(dto);
        return CreatedAtAction(nameof(Obtener), new { id = cita.Id }, cita);
    }

    [HttpPut("{id:int}/reprogramar")]
    [ProducesResponseType(typeof(Cita), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<Cita> Reprogramar(int id, CitaReprogramarDto dto)
        => Ok(service.Reprogramar(id, dto.NuevaFechaHora!.Value));

    [HttpPatch("{id:int}/confirmar")]
    [ProducesResponseType(typeof(Cita), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<Cita> Confirmar(int id) => Ok(service.Confirmar(id));

    [HttpPatch("{id:int}/atender")]
    [ProducesResponseType(typeof(Cita), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<Cita> Atender(int id) => Ok(service.Atender(id));

    /// <summary>Cancela la cita (borrado lógico).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(Cita), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<Cita> Cancelar(int id) => Ok(service.Cancelar(id));
}
