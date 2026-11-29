using AgenciaViajes.Domain.Abstractions;
using AgenciaViajes.Domain.Dtos.Habitacion;

namespace AgenciaViajes.Domain.Errors
{
    public class HabitacionErrors
    {
        public static Error HabitacionNoEncontrada(Guid id) => Error.NotFound("Habitacion.NoEncontrada", $"No se encontró la habitacion con ID '{id}.'");

        public static Error HabitacionesNoEncontradas(ParametrosBusquedaHabitacionDto dto) => Error.NotFound("Habitaciones.NoEncontradas", $"No se encontraron habitaciones con los parámetros '{dto.CiudadDestino} - {dto.FechaIngreso} - {dto.FechaSalida} - {dto.Capacidad}'.");
    }
}
