using AgenciaViajes.Domain.Dtos.Reserva;
using AgenciaViajes.Domain.Entities;

namespace AgenciaViajes.Domain.Repositories
{
    public interface IReservaRepository
    {
        Task<List<ReservacionesDto>> ObtenerReservasPorIdInvitadoAsync(Guid id);

        void Crear(Reserva reserva);
    }
}
