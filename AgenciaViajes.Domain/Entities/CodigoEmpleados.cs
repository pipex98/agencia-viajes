#nullable disable
using AgenciaViajes.Domain.Primitives;
using AgenciaViajes.Domain.ValueObjects;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AgenciaViajes.Domain.Entities;

public sealed class CodigoEmpleados : Entity
{
    public Guid IdEmpleado { get; set; }

    public Prefijo Prefijo { get; private set; }

    public Periodo Periodo { get; set; }

    public int ValorActual { get; init; }

    public Empleado Empleado { get; set; }

    public CodigoEmpleados() : base(Guid.Empty) { }

    internal CodigoEmpleados(
        Guid id,
        Empleado empleado,
        Prefijo prefijo,
        Periodo periodo)
        : base(id)
    {
        Empleado = empleado;
        Prefijo = prefijo;
        Periodo = periodo;
        ValorActual = 1;
    }
}