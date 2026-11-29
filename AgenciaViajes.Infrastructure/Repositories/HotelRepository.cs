using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgenciaViajes.Infrastructure.Repositories
{
    public class HotelRepository(AppDbContext dbContext) : IHotelRepository
    {
        public async Task<Hotel?> ObtenerHotelPorId(Guid id)
        {
            return await dbContext.Hoteles.FirstOrDefaultAsync(x => x.Id == id);
        }

        public void Crear(Hotel hotel)
        {
            dbContext.Hoteles.Add(hotel);
        }

    }
}
