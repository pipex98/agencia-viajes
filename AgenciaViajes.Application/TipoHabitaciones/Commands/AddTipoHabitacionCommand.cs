using AgenciaViajes.Domain.Dtos.TipoHabitacion;
using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.TipoHabitaciones.Commands
{
    public record AddTipoHabitacionCommand(UpsertTipoHabitacionDto dto) : IRequest<Result<TipoHabitacionDto>>;

    public class AddTipoHabitacionCommandHandler(ILogger<AddTipoHabitacionCommand> logger,
    ITipoHabitacionRepository tipoHabitacionRepository, IUnitOfWork unitOfWork, 
    IValidator<UpsertTipoHabitacionDto> validator, IMapper _mapper) 
    : IRequestHandler<AddTipoHabitacionCommand, Result<TipoHabitacionDto>>
    {
        public async Task<Result<TipoHabitacionDto>> Handle(AddTipoHabitacionCommand request, CancellationToken cancellationToken)
        {
            validator.ValidateAndThrow(request.dto);

            logger.LogInformation("Creando un nuevo tipo de habitación");

            var tipoHabitacion = TipoHabitacion.Create(
                Guid.NewGuid(),
                request.dto.Nombre,
                request.dto.Descripcion,
                request.dto.PrecioNoche,
                request.dto.Capacidad);

            tipoHabitacionRepository.Crear(tipoHabitacion);

            logger.LogInformation("Agregando el objeto tipo de habitación al contexto de base de datos");

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Tipo de habitación creado exitosamente con el ID: {IdTipoHabitacion}", tipoHabitacion.Id);

            return _mapper.Map<TipoHabitacionDto>(tipoHabitacion);
        }
    }

}
