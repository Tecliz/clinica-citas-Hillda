using System.Text.Json.Serialization;

namespace ClinicaElBuenPastor.Api.Models;

// Solo el estado de la cita se representa como texto en JSON.
[JsonConverter(typeof(JsonStringEnumConverter<EstadoCitaEnum>))]
public enum EstadoCitaEnum
{
    Pendiente,
    Confirmada,
    Atendida,
    Cancelada
}
