#nullable disable
using AgenciaViajes.Domain.Primitives;

namespace AgenciaViajes.Domain.Entities;

public sealed class MensajeBandejaSalida : AggregateRoot
{
    public string Tipo { get; set; }

    public string Contenido { get; set; }

    public DateTime OcurrioEnUtc { get; set; }

    public DateTime? ProcesadoEnUtc { get; set; }

    public string Error { get; set; }

    public MensajeBandejaSalida() : base(Guid.Empty) { }
}