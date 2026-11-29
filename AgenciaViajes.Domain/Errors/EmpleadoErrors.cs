using AgenciaViajes.Domain.Abstractions;

namespace AgenciaViajes.Domain.Errors
{
    public static class EmpleadoErrors
    {
        public static Error EmpleadoNoEncontrado(Guid id) => Error.NotFound("Empleado.NoEncontrado", $"No se encontró el empleado con ID '{id}.'");

        public static Error EmpleadoNoEncontrado(string codigo) => Error.NotFound("Empleado.NoEncontrado", $"No se encontró el empleado con código '{codigo}.'");

        public static Error EmpleadoNoAutenticado() => Error.NotFound("Empleado.NoAutenticado", "Codigo o clave invalidos");
    }
}
