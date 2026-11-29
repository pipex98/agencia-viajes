using AgenciaViajes.Domain.Entities;

namespace AgenciaViajes.Domain.Repositories
{
    public interface IRoleRepository
    {
        Task<Role?> ObtenerRolePorId(Guid id);
    }
}
