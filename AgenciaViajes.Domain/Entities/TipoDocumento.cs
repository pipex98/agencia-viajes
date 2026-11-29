#nullable disable
using AgenciaViajes.Domain.Primitives;

namespace AgenciaViajes.Domain.Entities;

public sealed class TipoDocumento : Entity
{
    public string Nombre { get; set; }

    public ICollection<Invitado> Huespedes { get; set; } = new List<Invitado>();

    public TipoDocumento() : base(Guid.Empty) { }
}