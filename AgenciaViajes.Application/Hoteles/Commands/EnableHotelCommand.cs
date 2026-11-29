using AgenciaViajes.Domain.Abstractions;
using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Hoteles.Commands
{
    public record EnableHotelCommand(Guid id) : IRequest<Result>;

    public class EnableHotelCommandHandler(IHotelRepository hotelRepository,
    IUnitOfWork unitOfWork, ILogger<EnableHotelCommand> _logger) 
    : IRequestHandler<EnableHotelCommand, Result>
    {
        public async Task<Result> Handle(EnableHotelCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Buscando hotel con ID: {IdHotel}", request.id);

            var hotel = await hotelRepository.ObtenerHotelPorId(request.id);

            if (hotel is null)
            {
                _logger.LogWarning("No se encontró el hotel con ID: {IdHotel}", request.id);

                return HotelErrors.HotelNoEncontrado(request.id);
            }

            hotel.Habilitar();

            await unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Hotel habilitado exitosamente con el ID: {IdHotel}", hotel.Id);

            return Result.Success();
        }
    }

}
