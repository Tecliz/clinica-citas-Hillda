using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Models;
using ClinicaElBuenPastor.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaElBuenPastor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class PacientesController(IPacienteService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<Paciente>), StatusCodes.Status200OK)]
    public ActionResult<List<Paciente>> Listar() => Ok(service.Listar());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Paciente), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<Paciente> Obtener(int id) => Ok(service.Obtener(id));

    [HttpPost]
    [ProducesResponseType(typeof(Paciente), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<Paciente> Crear(PacienteDto dto)
    {
        var registro = service.Crear(dto);
        return CreatedAtAction(nameof(Obtener), new { id = registro.Id }, registro);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Paciente), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<Paciente> Actualizar(int id, PacienteDto dto) => Ok(service.Actualizar(id, dto));

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult Eliminar(int id)
    {
        service.Eliminar(id);
        return NoContent();
    }
}
