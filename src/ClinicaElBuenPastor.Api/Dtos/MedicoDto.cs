using System.ComponentModel.DataAnnotations;

namespace ClinicaElBuenPastor.Api.Dtos;

public class MedicoDto
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Especialidad { get; set; } = string.Empty;
}
