using AgenciaViajes.Domain.Entities;

namespace AgenciaViajes.Domain.Repositories
{
    public interface IHotelRepository
    {
        Task<Hotel?> ObtenerHotelPorId(Guid id);

        void Crear(Hotel hotel);
    }
}
