using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Models;
using ClinicaElBuenPastor.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaElBuenPastor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class MedicosController(IMedicoService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<Medico>), StatusCodes.Status200OK)]
    public ActionResult<List<Medico>> Listar() => Ok(service.Listar());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Medico), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<Medico> Obtener(int id) => Ok(service.Obtener(id));

    [HttpPost]
    [ProducesResponseType(typeof(Medico), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<Medico> Crear(MedicoDto dto)
    {
        var registro = service.Crear(dto);
        return CreatedAtAction(nameof(Obtener), new { id = registro.Id }, registro);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Medico), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<Medico> Actualizar(int id, MedicoDto dto) => Ok(service.Actualizar(id, dto));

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
