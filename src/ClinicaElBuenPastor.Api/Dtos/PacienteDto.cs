using System.ComponentModel.DataAnnotations;

namespace ClinicaElBuenPastor.Api.Dtos;

public class PacienteDto
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(12, MinimumLength = 8)]
    public string Documento { get; set; } = string.Empty;

    [Required, Phone]
    public string Telefono { get; set; } = string.Empty;
}
