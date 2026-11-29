using AgenciaViajes.Domain.Dtos.Reserva;
using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Reservas.Queries
{
    public record ObtenerReservacionesPorIdInvitadoQuery(Guid id) : IRequest<Result<List<ReservacionesDto>>>;

    public class ObtenerReservacionesQueryHandler(IReservaRepository reservaRepository,
    ILogger<ObtenerReservacionesPorIdInvitadoQuery> _logger) 
    : IRequestHandler<ObtenerReservacionesPorIdInvitadoQuery, Result<List<ReservacionesDto>>>
    {
        public async Task<Result<List<ReservacionesDto>>> Handle(ObtenerReservacionesPorIdInvitadoQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Buscando reservaciones del invitado con ID: {IdInvitado}", request.id);

            var reservaciones = await reservaRepository.ObtenerReservasPorIdInvitadoAsync(request.id);

            if (reservaciones.Count == 0)
            {
                _logger.LogWarning("No se encontraron reservaciones del invitado con ID: {IdInvitado}", request.id);

                return ReservaErrors.ReservacionesNoEncontradas(request.id);
            }

            _logger.LogInformation("Reservaciones encontradas del invitado con ID: {IdInvitado}", request.id);

            return reservaciones;
        }
    }
}
