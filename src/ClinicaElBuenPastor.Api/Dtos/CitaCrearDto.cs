using System.ComponentModel.DataAnnotations;

namespace ClinicaElBuenPastor.Api.Dtos;

public class CitaCrearDto
{
    [Required, Range(1, int.MaxValue)]
    public int PacienteId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int MedicoId { get; set; }

    [Required]
    public DateTime? FechaHora { get; set; }

    [Required, StringLength(200, MinimumLength = 5)]
    public string Motivo { get; set; } = string.Empty;
}
