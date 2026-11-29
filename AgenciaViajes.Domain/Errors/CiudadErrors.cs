using AgenciaViajes.Domain.Abstractions;

namespace AgenciaViajes.Domain.Errors
{
    public static class CiudadErrors
    {
        public static Error CiudadNoEncontrada(Guid id) => Error.NotFound("Ciudad.NoEncontrada", $"No se encontró la ciudad con ID '{id}.'");
    }
}
