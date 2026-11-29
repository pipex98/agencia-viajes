#nullable disable
using AgenciaViajes.Domain.Primitives;

namespace AgenciaViajes.Domain.Entities;

public sealed class Ciudad : Entity
{
    public string Nombre { get; set; }

    public ICollection<Hotel> Hoteles { get; set; } = new List<Hotel>();

    public Ciudad() : base(Guid.Empty) { }
}