using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Habitaciones.Commands
{
    public record DisableHabitacionCommand(Guid id) : IRequest<Result>;

    public class DisableHabitacionCommandHandler(IHabitacionRepository habitacionRepository,
    IUnitOfWork unitOfWork, ILogger<DisableHabitacionCommand> _logger) 
    : IRequestHandler<DisableHabitacionCommand, Result>
    {
        public async Task<Result> Handle(DisableHabitacionCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Buscando habitación con ID: {IdHabitacion}", request.id);

            var habitacion = await habitacionRepository.ObtenerHabitacionPorIdAsync(request.id);

            if (habitacion is null)
            {
                _logger.LogWarning("No se encontró la habitación con ID: {IdHabitacion}", request.id);

                return HabitacionErrors.HabitacionNoEncontrada(request.id);
            }

            habitacion.Deshabilitar();

            await unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Habitacion deshabilitada exitosamente con el ID: {IdHabitacion}", habitacion.Id);

            return Result.Success();
        }
    }

}
