using AgenciaViajes.Domain.Abstractions;

namespace AgenciaViajes.Domain.Errors
{
    public static class TipoHabitacionErrors
    {
        public static Error TipoHabitacionNoEncontrada(Guid id) => Error.NotFound("TipoHabitacion.NoEncontrada", $"No se encontró el tipo de habitación con ID '{id}.'");
    }
}
