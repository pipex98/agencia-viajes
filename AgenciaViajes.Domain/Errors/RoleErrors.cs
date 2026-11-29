using AgenciaViajes.Domain.Abstractions;

namespace AgenciaViajes.Domain.Errors
{
    public static class RoleErrors
    {
        public static Error RoleNoEncontrado(Guid id) => Error.NotFound("Role.NoEncontrado", $"No se encontró el rol con ID '{id}.'");
    }
}
