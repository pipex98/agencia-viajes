#nullable disable
using AgenciaViajes.Domain.Enums;
using AgenciaViajes.Domain.Exceptions;
using AgenciaViajes.Domain.Primitives;

namespace AgenciaViajes.Domain.Entities;

public sealed class Habitacion : AggregateRoot
{
    public Guid IdHotel { get; private set; }

    public Guid IdTipoHabitacion { get; private set; }

    public EstadoHabitacion Estado { get; private set; }

    public Hotel Hotel { get; private set; }

    public TipoHabitacion TipoHabitacion { get; private set; }

    public ICollection<Reserva> Reservas { get; private set; } = new List<Reserva>();

    public Habitacion() : base(Guid.Empty) { }

    internal Habitacion(
        Guid id,
        Hotel hotel,
        TipoHabitacion tipoHabitacion)
        : base(id)
    {
        Hotel = hotel;
        TipoHabitacion = tipoHabitacion;
        Estado = EstadoHabitacion.Habilitada;
    }

    public static Habitacion Crear(
        Guid id,
        Hotel hotel,
        TipoHabitacion tipoHabitacion)
    {
        var habitacion = new Habitacion(
            Guid.NewGuid(),
            hotel,
            tipoHabitacion);

        return habitacion;
    }

    public void Actualizar(
        Hotel hotel,
        TipoHabitacion tipoHabitacion)
    {
        Hotel = hotel;
        TipoHabitacion = tipoHabitacion;
    }

    public void Reservar()
    {
        if (Estado == EstadoHabitacion.Deshabilitada)
        {
            throw new DomainException("La habitacion se encuentra deshabilitada.");
        }

        if (Estado == EstadoHabitacion.Reservada)
        {
            throw new DomainException("La habitacion ya está reservada.");
        }

        Estado = EstadoHabitacion.Reservada;
    }

    public void Habilitar()
    {
        Estado = EstadoHabitacion.Habilitada;
    }

    public void Deshabilitar() 
    {
        Estado = EstadoHabitacion.Deshabilitada;
    }
}