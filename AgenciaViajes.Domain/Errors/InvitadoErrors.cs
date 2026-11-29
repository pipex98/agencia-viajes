using AgenciaViajes.Domain.Abstractions;

namespace AgenciaViajes.Domain.Errors
{
    public static class InvitadoErrors
    {
        public static Error InvitadoNoEncontrado(Guid id) => Error.NotFound("Invitado.NoEncontrado", $"No se encontró el invitado con ID '{id}.'");

        public static Error InvitadoNoEncontrado(string correoElectronico) => Error.NotFound("Invitado.NoEncontrado", $"No se encontró invitado con correo electrónico '{correoElectronico}.'");

        public static Error InvitadoNoAutenticado() => Error.NotFound("Invitado.NoAutenticado", "Usuario o clave invalidos");

    }
}
