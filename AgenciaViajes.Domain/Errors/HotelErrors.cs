using AgenciaViajes.Domain.Abstractions;

namespace AgenciaViajes.Domain.Errors
{
    public static class HotelErrors
    {
        public static Error HotelNoEncontrado(Guid id) => Error.NotFound("Hotel.NoEncontrado", $"No se encontró el hotel con ID '{id}.'");
    }
}
