#nullable disable
using AgenciaViajes.Domain.Primitives;

namespace AgenciaViajes.Domain.Entities;

public sealed class DetalleReserva : Entity
{
    public Guid IdReserva { get; private set; }

    public string Concepto { get; private set; }

    public int Cantidad { get; private set; }

    public decimal PrecioUnitario { get; private set; }

    public decimal Importe { get; private set; }

    public Reserva Reserva { get; private set; }

    public DetalleReserva(): base(Guid.Empty) { }

    internal DetalleReserva(
        Guid id,
        string concepto,
        int cantidad,
        decimal precioUnitario)
        : base(id)
    {
        Concepto = concepto;
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
        Importe = CalcularImporte();
    }

    public decimal CalcularImporte()
    {
        return Cantidad * PrecioUnitario;
    }
}