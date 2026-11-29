using AgenciaViajes.Domain.Abstractions;

namespace AgenciaViajes.Domain.Errors
{
    public static class ReservaErrors
    {
        public static Error ReservacionesNoEncontradas(Guid id) => Error.NotFound("Reservaciones.NoEncontradas", $"No se encontraron reservaciones con ID '{id}.'");
    }
}
