using AgenciaViajes.Domain.Dtos.Habitacion;
using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Habitaciones.Commands
{
    public record AssignHabitacionCommand(UpsertHabitacionDto dto) : IRequest<Result<HabitacionDto>>;

    public class AssignHabitacionCommandHandler(IHabitacionRepository habitacionRepository,
    IHotelRepository hotelRepository, ITipoHabitacionRepository tipoHabitacionRepository,
    IUnitOfWork unitOfWork, ILogger<AssignHabitacionCommand> _logger, 
    IValidator<UpsertHabitacionDto> _validator, IMapper _mapper)
    : IRequestHandler<AssignHabitacionCommand, Result<HabitacionDto>>
    {
        public async Task<Result<HabitacionDto>> Handle(AssignHabitacionCommand request, CancellationToken cancellationToken)
        {
            _validator.ValidateAndThrow(request.dto);

            _logger.LogInformation("Buscando hotel con ID: {IdHotel}", request.dto.IdHotel);

            var hotel = await hotelRepository.ObtenerHotelPorId(request.dto.IdHotel);

            if (hotel is null)
            {
                _logger.LogWarning("No se encontró el hotel con ID: {IdHotel}", request.dto.IdHotel);

                return HotelErrors.HotelNoEncontrado(request.dto.IdHotel);
            }

            var tipoHabitacion = await tipoHabitacionRepository.ObtenerTipoHabitacionPorIdAsync(request.dto.IdTipoHabitacion);

            if (tipoHabitacion is null)
            {
                _logger.LogWarning("No se encontró el tipo de habitación con ID: {IdTipoHabitacion}", request.dto.IdTipoHabitacion);

                return TipoHabitacionErrors.TipoHabitacionNoEncontrada(request.dto.IdTipoHabitacion);
            }

            var habitacion = Habitacion.Crear(
                Guid.NewGuid(),
                hotel,
                tipoHabitacion
            );

            _logger.LogInformation("Agregando el objeto habitacion al DbSet");

            habitacionRepository.Crear(habitacion);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Habitacion creada exitosamente con el ID: {IdHabitacion}", habitacion.Id);

            return _mapper.Map<HabitacionDto>(habitacion);
        }
    }
}
