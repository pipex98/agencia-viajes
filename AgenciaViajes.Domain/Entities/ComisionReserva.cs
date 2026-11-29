#nullable disable
using AgenciaViajes.Domain.Enums;
using AgenciaViajes.Domain.Exceptions;
using AgenciaViajes.Domain.Primitives;

namespace AgenciaViajes.Domain.Entities;

public sealed class ComisionReserva : Entity
{
    public Guid IdReserva { get; private set; }

    public decimal MontoBaseReserva { get; private set; }

    public decimal MontoComision { get; private set; }

    public DateTime FechaCalculo { get; private set; }

    public EstadoComisionReserva Estado { get; private set; }

    public Reserva Reserva { get; private set; }

    public ComisionReserva() : base(Guid.Empty) { }

    internal ComisionReserva(
        Guid id,
        decimal montoBaseReserva)
        : base(id)
    {
        MontoBaseReserva = montoBaseReserva;
        FechaCalculo = DateTime.Now;
        MontoComision = CalcularComision();
        Estado = EstadoComisionReserva.Pendiente;
    }

    public void Validar(decimal montoBaseReserva)
    {
        if (montoBaseReserva <= 0)
        {
            throw new DomainException("El monto base de la reserva debe ser mayor que cero.");
        }
    }

    public decimal CalcularComision()
    {
        return MontoBaseReserva * 0.50m;
    }
}