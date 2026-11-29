using AgenciaViajes.Domain.Dtos.Habitacion;
using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Habitaciones.Commands
{
    public record UpdateHabitacionCommand(Guid id, UpsertHabitacionDto dto) : IRequest<Result<HabitacionDto>>;

    public class UpdateHabitacionCommandHandler(IHabitacionRepository habitacionRepository,
    IHotelRepository hotelRepository, ITipoHabitacionRepository tipoHabitacionRepository,
    IUnitOfWork unitOfWork, ILogger<UpdateHabitacionCommand> _logger, 
    IValidator<UpsertHabitacionDto> _validator, IMapper _mapper)
    : IRequestHandler<UpdateHabitacionCommand, Result<HabitacionDto>>
    {
        public async Task<Result<HabitacionDto>> Handle(UpdateHabitacionCommand request, CancellationToken cancellationToken)
        {
            _validator.ValidateAndThrow(request.dto);

            _logger.LogInformation("Buscando habitacion con ID: {IdHabitacion}", request.id);

            var habitacion = await habitacionRepository.ObtenerHabitacionPorIdAsync(request.id);

            if (habitacion is null)
            {
                _logger.LogWarning("No se encontró la habitacion con ID: {IdHabitacion}", request.id);

                return HabitacionErrors.HabitacionNoEncontrada(request.id);
            }

            _logger.LogInformation("Buscando hotel con ID: {IdHotel}", request.dto.IdHotel);

            var hotel = await hotelRepository.ObtenerHotelPorId(request.dto.IdHotel);

            if (hotel is null)
            {
                _logger.LogWarning("No se encontró el hotel con ID: {IdHotel}", request.dto.IdHotel);

                return HotelErrors.HotelNoEncontrado(request.dto.IdHotel);
            }

            _logger.LogInformation("Buscando tipo de habitación con ID: {IdTipoHabitacion}", request.dto.IdTipoHabitacion);

            var tipoHabitacion = await tipoHabitacionRepository.ObtenerTipoHabitacionPorIdAsync(request.dto.IdTipoHabitacion);

            if (tipoHabitacion is null)
            {
                _logger.LogWarning("No se encontró el tipo de habitación con ID: {IdTipoHabitacion}", request.dto.IdTipoHabitacion);

                return TipoHabitacionErrors.TipoHabitacionNoEncontrada(request.dto.IdTipoHabitacion);
            }

            habitacion.Actualizar(
                hotel,
                tipoHabitacion
            );

            await unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Habitacion actualizada exitosamente con el ID: {IdHabitacion}", habitacion.Id);

            return _mapper.Map<HabitacionDto>(habitacion);
        }
    }
}
