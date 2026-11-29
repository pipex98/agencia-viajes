using AgenciaViajes.Domain.Abstractions;

namespace AgenciaViajes.Domain.Errors
{
    public class GeneroErrors
    {
        public static Error GeneroNoEncontrado(Guid id) => Error.NotFound("Genero.NoEncontrado", $"No se encontró el género con ID '{id}.'");
    }
}
