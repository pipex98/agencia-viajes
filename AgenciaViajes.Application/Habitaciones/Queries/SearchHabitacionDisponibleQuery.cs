using AgenciaViajes.Domain.Dtos.Habitacion;
using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Habitaciones.Queries
{
    public record SearchHabitacionDisponibleQuery(ParametrosBusquedaHabitacionDto dto) : IRequest<Result<List<HabitacionesDto>>>;

    public class SearchHabitacionDisponibleQueryHandler(IHabitacionRepository habitacionRepository,
    ILogger<SearchHabitacionDisponibleQuery> _logger) 
    : IRequestHandler<SearchHabitacionDisponibleQuery, Result<List<HabitacionesDto>>>
    {
        public async Task<Result<List<HabitacionesDto>>> Handle(SearchHabitacionDisponibleQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Calculando los dias de estancia con las fechas {FechaIngreso} - {FechaSalida}", request.dto.FechaIngreso, request.dto.FechaSalida);

            int diasEstancia = (request.dto.FechaSalida - request.dto.FechaIngreso).Days;

            _logger.LogInformation("Buscando habitaciones disponibles con los parametros {CiudadDestino} - {FechaIngreso} - {FechaSalida} - {Capacidad}", request.dto.CiudadDestino, 
            request.dto.FechaIngreso, request.dto.FechaSalida, request.dto.Capacidad);

            var habitaciones = await habitacionRepository.ObtenerHabitacionesDisponibles(
                request.dto, 
                diasEstancia
            );

            if (habitaciones.Count == 0)
            {
                _logger.LogWarning("No se encontraron habitaciones con los parametros {CiudadDestino} - {FechaIngreso} - {FechaSalida} - {Capacidad}", 
                request.dto.CiudadDestino, request.dto.FechaIngreso, request.dto.FechaSalida, request.dto.Capacidad);

                return HabitacionErrors.HabitacionesNoEncontradas(request.dto);
            }

            _logger.LogInformation("Habitaciones encontradas exitosamente");

            return habitaciones;
        }
    }
}
