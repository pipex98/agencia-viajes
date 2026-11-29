using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgenciaViajes.Infrastructure.Repositories
{
    public class GeneroRepository(AppDbContext dbContext) : IGeneroRepository
    {
        public async Task<Genero?> ObtenerGeneroPorIdAsync(Guid id)
        {
            return await dbContext.Generos.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
