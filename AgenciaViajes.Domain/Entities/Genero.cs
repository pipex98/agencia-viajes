#nullable disable
using AgenciaViajes.Domain.Primitives;

namespace AgenciaViajes.Domain.Entities;

public sealed class Genero : Entity
{
    public string Nombre { get; set; }

    public ICollection<Invitado> Huespedes { get; set; } = new List<Invitado>();

    public Genero() : base(Guid.Empty) { }
}