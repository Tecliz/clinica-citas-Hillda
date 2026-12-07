using System.ComponentModel.DataAnnotations;

namespace ClinicaElBuenPastor.Api.Dtos;

public class CitaReprogramarDto
{
    [Required]
    public DateTime? NuevaFechaHora { get; set; }
}
