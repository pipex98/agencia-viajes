#nullable disable
using AgenciaViajes.Domain.Enums;
using AgenciaViajes.Domain.Primitives;

namespace AgenciaViajes.Domain.Entities;

public sealed class Hotel : AggregateRoot
{
    public Guid IdCiudad { get; private set; }

    public string Nombre { get; private set; }

    public string Direccion { get; private set; }

    public string Descripcion { get; private set; }

    public EstadoHotel Estado { get; private set; }

    public ICollection<Habitacion> Habitaciones { get; private set; } = new List<Habitacion>();

    public ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();

    public Ciudad Ciudad { get; private set; }

    public Hotel() : base(Guid.Empty) { }

    internal Hotel(
        Guid id,
        Ciudad ciudad,
        string nombre,
        string direccion,
        string descripcion)
        : base(id)
    {
        Ciudad = ciudad;
        Nombre = nombre;
        Direccion = direccion;
        Descripcion = descripcion;
        Estado = EstadoHotel.Habilitado;
    }

    public static Hotel Crear(
        Guid Id,
        Ciudad ciudad,
        string nombre,
        string direccion,
        string descripcion)
    {
        var hotel = new Hotel(
            Guid.NewGuid(),
            ciudad, 
            nombre, 
            direccion, 
            descripcion);

        return hotel;
    }

    public void Actualizar(
        Ciudad ciudad,
        string nombre,
        string direccion,
        string descripcion)
    {
        Ciudad = ciudad;
        Nombre = nombre;
        Direccion = direccion;
        Descripcion = descripcion;
    }

    public void Habilitar()
    {
        Estado = EstadoHotel.Habilitado;
    }

    public void Deshabilitar()
    {
        Estado = EstadoHotel.Deshabilitado;
    }
}