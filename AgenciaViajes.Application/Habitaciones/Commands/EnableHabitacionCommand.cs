using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Habitaciones.Commands
{
    public record EnableHabitacionCommand(Guid id) : IRequest<Result>;

    public class EnableHabitacionCommandHandler(IHabitacionRepository habitacionRepository,
    IUnitOfWork unitOfWork, ILogger<EnableHabitacionCommand> _logger) 
    : IRequestHandler<EnableHabitacionCommand, Result>
    {
        public async Task<Result> Handle(EnableHabitacionCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Buscando habitación con ID: {IdHabitacion}", request.id);

            var habitacion = await habitacionRepository.ObtenerHabitacionPorIdAsync(request.id);

            if (habitacion is null)
            {
                _logger.LogWarning("No se encontró la habitacion con ID: {IdHabitacion}", request.id);

                return HabitacionErrors.HabitacionNoEncontrada(request.id);
            }

            habitacion.Habilitar();

            await unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Habitacion habilitada exitosamente con el ID: {IdHabitacion}", habitacion.Id);

            return Result.Success();
        }
    }

}
