
#nullable disable
using AgenciaViajes.Domain.Primitives;

namespace AgenciaViajes.Domain.Entities;

public sealed class EmpleadoRole : Entity
{
    public Guid IdEmpleado { get; private set; }

    public Guid IdRole { get; private set; }

    public Empleado Empleado { get; private set; }

    public Role Role { get; private set; }

    public EmpleadoRole() : base(Guid.Empty) { }

    internal EmpleadoRole(
        Guid id,
        Role role)
        : base(id)
    {
        Role = role;
    }
}