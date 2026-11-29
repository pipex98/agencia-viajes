using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgenciaViajes.Infrastructure.Repositories
{
    public class EmpleadoRepository(AppDbContext dbContext) : IEmpleadoRepository
    {
        public async Task<Empleado?> ObtenerEmpleadoConRolesPorId(Guid id)
        {
            return await dbContext.Empleados.Include(e => e.EmpleadoRoles).FirstOrDefaultAsync(x => x.Id == id);
        }

        public void Crear(Empleado empleado)
        {
            dbContext.Empleados.Add(empleado);
        }

    }
}
