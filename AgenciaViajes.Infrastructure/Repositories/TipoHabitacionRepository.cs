using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgenciaViajes.Infrastructure.Repositories
{
    public class TipoHabitacionRepository(AppDbContext dbContext) : ITipoHabitacionRepository
    {
        public async Task<TipoHabitacion?> ObtenerTipoHabitacionPorIdAsync(Guid id)
        {
            return await dbContext.TipoHabitaciones.FirstOrDefaultAsync(x => x.Id == id);
        }

        public void Crear(TipoHabitacion tipoHabitacion)
        {
            dbContext.TipoHabitaciones.Add(tipoHabitacion);
        }
    }
}
