#nullable disable
using AgenciaViajes.Domain.Primitives;
using AgenciaViajes.Domain.ValueObjects;

namespace AgenciaViajes.Domain.Entities;

public sealed class Invitado : AggregateRoot
{
    public Guid IdTipoDocumento { get; private set; }

    public Guid IdGenero { get; private set; }

    public string Nombres { get; private set; }

    public string Apellidos { get; private set; }

    public DateOnly FechaNacimiento { get; private set; }

    public string Direccion { get; private set; }

    public string Telefono { get; private set; }

    public Email CorreoElectronico { get; private set; }

    public string Contraseña { get; private set; }

    public Genero Genero { get; private set; }

    public TipoDocumento TipoDocumento { get; private set; }

    public ICollection<Reserva> Reservas { get; private set; } = new List<Reserva>();

    public Invitado() : base(Guid.Empty) { }

    internal Invitado(
        Guid id,
        Genero genero,
        TipoDocumento tipoDocumento,
        string nombres,
        string apellidos,
        DateOnly fechaNacimiento,
        string correoElectronico,
        string contraseña,
        string telefono)
        :base(id)
    {
        Genero = genero;
        TipoDocumento = tipoDocumento;
        Nombres = nombres;
        Apellidos = apellidos;
        FechaNacimiento = fechaNacimiento;
        CorreoElectronico = new Email(correoElectronico);
        Contraseña = contraseña;
        Telefono = telefono;
    }

    public static Invitado Crear(
        Guid id,
        Genero genero,
        TipoDocumento tipoDocumento,
        string nombres,
        string apellidos,
        DateOnly fechaNacimiento,
        string correoElectronico,
        string contraseña,
        string telefono)
    {
        var huesped = new Invitado(
            Guid.NewGuid(),
            genero,
            tipoDocumento,
            nombres,
            apellidos,
            fechaNacimiento,
            correoElectronico,
            contraseña,
            telefono
        );

        return huesped;
    }

    public void Actualizar(
        Genero genero,
        TipoDocumento tipoDocumento,
        string nombres,
        string apellidos,
        DateOnly fechaNacimiento,
        string correoElectronico,
        string contraseña,
        string telefono)
    {
        Genero = genero;
        TipoDocumento = tipoDocumento;
        Nombres = nombres;
        Apellidos = apellidos;
        FechaNacimiento = fechaNacimiento;
        CorreoElectronico = new Email(correoElectronico);
        Contraseña = contraseña;
        Telefono = telefono;
    }
}