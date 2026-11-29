#nullable disable
using AgenciaViajes.Domain.Primitives;

namespace AgenciaViajes.Domain.Entities;

public sealed class TipoHabitacion : AggregateRoot
{
    public string Nombre { get; set; }

    public string Descripcion { get; set; }

    public decimal PrecioNoche { get; set; }

    public int Capacidad { get; set; }

    public ICollection<Habitacion> Habitaciones { get; set; } = new List<Habitacion>();

    public TipoHabitacion() : base(Guid.Empty) { }

    internal TipoHabitacion(
        Guid id,
        string nombre,
        string descripcion,
        decimal precioNoche,
        int capacidad) 
        : base(id)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        PrecioNoche = precioNoche;
        Capacidad = capacidad;
    }

    public static TipoHabitacion Create(
        Guid id,
        string nombre,
        string descripcion,
        decimal precioNoche,
        int capacidad)
    {
        var tipoHabitacion = new TipoHabitacion(
            Guid.NewGuid(),
            nombre,
            descripcion,
            precioNoche,
            capacidad);

        return tipoHabitacion;
    }

    public void Actualizar(
        string nombre,
        string descripcion,
        decimal precioNoche,
        int capacidad)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        PrecioNoche = precioNoche;
        Capacidad = capacidad;
    }
}