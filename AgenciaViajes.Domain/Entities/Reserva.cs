#nullable disable
using AgenciaViajes.Domain.DomainEvents;
using AgenciaViajes.Domain.Enums;
using AgenciaViajes.Domain.Primitives;
using AgenciaViajes.Domain.Utils;
using AgenciaViajes.Domain.ValueObjects;

namespace AgenciaViajes.Domain.Entities;

public sealed class Reserva : AggregateRoot
{
    public Guid IdInvitado { get; private set; }

    public Guid IdHabitacion { get; private set; }

    public DateTime FechaReserva { get; private set; }

    public DateTime FechaIngreso { get; private set; }

    public DateTime FechaSalida { get; private set; }

    public string ContactoEmergencia { get; private set; }

    public decimal Subtotal { get; private set; }

    public Dinero Total { get; set; }

    public EstadoReserva Estado { get; private set; }

    public ICollection<ComisionReserva> ComisionReservas { get; private set; } = new List<ComisionReserva>();

    public ICollection<DetalleReserva> DetalleReservas { get; private set; } = new List<DetalleReserva>();

    public ICollection<CorrelativoReserva> CorrelativoReservas { get; set; } = new List<CorrelativoReserva>();

    public Habitacion Habitacion { get; private set; }

    public Invitado Invitado { get; private set; }

    public Reserva() : base(Guid.Empty) { }

    internal Reserva(
        Guid id,
        Habitacion habitacion,
        Invitado invitado,
        DateTime fechaIngreso,
        DateTime fechaSalida,
        string contactoEmergencia)
        : base(id)
    {
        Habitacion = habitacion;
        Invitado = invitado;
        FechaReserva = DateTime.Now;
        FechaIngreso = fechaIngreso;
        FechaSalida = fechaSalida;
        ContactoEmergencia = contactoEmergencia;
        Estado = EstadoReserva.Confirmada;
    }

    public static Reserva Crear(
        Guid id,
        Habitacion habitacion,
        Invitado invitado,
        DateTime fechaIngreso,
        DateTime fechaSalida,
        string contactoEmergencia)
    {
        var reserva = new Reserva(
            Guid.NewGuid(),
            habitacion,
            invitado,
            fechaIngreso,
            fechaSalida,
            contactoEmergencia);

        return reserva;
    }

    public void AgregarDetalle(string concepto, int cantidad, decimal precioUnitario)
    {
        DetalleReservas.Add(new DetalleReserva(
            Guid.NewGuid(),
            concepto,
            cantidad,
            precioUnitario));
    }

    public decimal AgregarComision(decimal montoBaseReserva)
    {
        var comisionReserva = new ComisionReserva(
            Guid.NewGuid(), 
            montoBaseReserva);

        comisionReserva.Validar(montoBaseReserva);

        ComisionReservas.Add(comisionReserva);

        return comisionReserva.CalcularComision();
    }

    public CorrelativoReserva GenerarCodigoCorrelativo(Reserva reserva, Prefijo prefijo, Periodo periodo)
    {
        var correlativoReserva = new CorrelativoReserva(
            Guid.NewGuid(),
            reserva,
            prefijo,
            periodo);

        RaiseDomainEvent(new ReservaCreadaDomainEvent(Invitado.Id, Habitacion.Id));

        return correlativoReserva;
    }

    public void CalcularSubtotal()
    {
        Subtotal = DetalleReservas.Sum(x => x.Importe);
    }

    public void CalcularTotal()
    {
        Total = Dinero.Crear(MathUtils.RedondearDecimal(Subtotal + Subtotal * 0.19m), "COP");
    }
}