using AgenciaViajes.Domain.Dtos.TipoHabitacion;
using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.TipoHabitaciones.Commands
{
    public record UpdateTipoHabitacionCommand(Guid id, UpsertTipoHabitacionDto dto) : IRequest<Result<TipoHabitacionDto>>;

    public class UpdateTipoHabitacionCommandHandler(ITipoHabitacionRepository tipoHabitacionRepository,
    ILogger<UpdateTipoHabitacionCommand> _logger, IUnitOfWork unitOfWork, 
    IValidator<UpsertTipoHabitacionDto> _validator, IMapper _mapper)
    : IRequestHandler<UpdateTipoHabitacionCommand, Result<TipoHabitacionDto>>
    {
        public async Task<Result<TipoHabitacionDto>> Handle(UpdateTipoHabitacionCommand request, CancellationToken cancellationToken)
        {
            _validator.ValidateAndThrow(request.dto);

            _logger.LogInformation("Buscando el tipo de habitación con ID: {IdTipoHabitacion}", request.id);

            var tipoHabitacion = await tipoHabitacionRepository.ObtenerTipoHabitacionPorIdAsync(request.id);

            if (tipoHabitacion is null)
            {
                _logger.LogWarning("No se encontró el tipo de habitación con ID: {IdTipoHabitacion}", request.id);

                return TipoHabitacionErrors.TipoHabitacionNoEncontrada(request.id);
            }

            tipoHabitacion.Actualizar(
                request.dto.Nombre,
                request.dto.Descripcion,
                request.dto.PrecioNoche,
                request.dto.Capacidad
            );

            await unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Tipo de habitación actualizado exitosamente con el ID: {IdTipoHabitacion}", tipoHabitacion.Id);

            return _mapper.Map<TipoHabitacionDto>(tipoHabitacion);
        }
    }
}
