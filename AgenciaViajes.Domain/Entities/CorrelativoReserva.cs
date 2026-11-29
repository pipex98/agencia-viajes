
#nullable disable
using AgenciaViajes.Domain.Primitives;
using AgenciaViajes.Domain.ValueObjects;

namespace AgenciaViajes.Domain.Entities;

public sealed class CorrelativoReserva : AggregateRoot
{
    public Prefijo Prefijo { get; private set; }

    public Periodo Periodo { get; private set; }

    public int ValorActual { get; init; }

    public Guid IdReserva { get; private set; }

    public Reserva Reserva { get; private set; }

    public CorrelativoReserva() : base(Guid.Empty) { }

    internal CorrelativoReserva(
        Guid id,
        Reserva reserva,
        Prefijo prefijo,
        Periodo periodo)
        : base(id)
    {
        Reserva = reserva;
        Prefijo = prefijo;
        Periodo = periodo;
        ValorActual = 1;
    }

    public static CorrelativoReserva Crear(
        Guid id,
        Reserva reserva,
        Prefijo prefijo,
        Periodo periodo)
    {
        var contadorCorrelativo = new CorrelativoReserva(
            Guid.NewGuid(),
            reserva,
            prefijo, 
            periodo);

        return contadorCorrelativo;
    }
}