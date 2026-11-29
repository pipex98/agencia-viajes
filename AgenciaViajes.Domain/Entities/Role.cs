
#nullable disable
namespace AgenciaViajes.Domain.Entities;

public sealed class Role
{
    public Guid Id { get; set; }

    public string Nombre { get; set; }

    public ICollection<EmpleadoRole> EmpleadoRoles { get; set; } = new List<EmpleadoRole>();
}