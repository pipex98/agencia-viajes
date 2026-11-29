using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgenciaViajes.Infrastructure.Repositories
{
    public class CiudadRepository(AppDbContext dbContext): ICiudadRepository
    {
        public async Task<Ciudad?> ObtenerCiudadPorId(Guid id)
        {
            return await dbContext.Ciudades.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
