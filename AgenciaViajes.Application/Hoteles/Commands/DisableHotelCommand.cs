using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Hoteles.Commands
{
    public record DisableHotelCommand(Guid id) : IRequest<Result>;

    public class DisableHotelCommandHandler(IHotelRepository hotelRepository,
    IUnitOfWork unitOfWork, ILogger<DisableHotelCommand> _logger)
    : IRequestHandler<DisableHotelCommand, Result>
    {
        public async Task<Result> Handle(DisableHotelCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Buscando hotel con el ID: {IdHotel}", request.id);

            var hotel = await hotelRepository.ObtenerHotelPorId(request.id);

            if (hotel is null)
            {
                _logger.LogWarning("No se encontró el hotel con ID: {IdHotel}", request.id);

                return HotelErrors.HotelNoEncontrado(request.id);
            }

            hotel.Deshabilitar();

            await unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Hotel desabilitado exitosamente con el ID: {IdHotel}", hotel.Id);

            return Result.Success();
        }
    }
}
