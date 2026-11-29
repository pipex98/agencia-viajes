using AgenciaViajes.Domain.Entities;

namespace AgenciaViajes.Domain.Repositories
{
    public interface IEmpleadoRepository
    {
        Task<Empleado?> ObtenerEmpleadoConRolesPorId(Guid id);

        void Crear(Empleado empleado);
    }
}
