
#nullable disable
using AgenciaViajes.Domain.Enums;
using AgenciaViajes.Domain.Primitives;
using AgenciaViajes.Domain.ValueObjects;

namespace AgenciaViajes.Domain.Entities;

public sealed class Empleado : AggregateRoot
{
    public Guid IdHotel { get; private set; }

    public string Nombres { get; private set; }

    public string Apellidos { get; private set; }

    public decimal Salario { get; private set; }

    public DateOnly FechaNacimiento { get; private set; }

    public string Telefono { get; private set; }

    public DateOnly FechaContratacion { get; private set; }

    public Email CorreoElectronico { get; private set; }

    public string Contraseña { get; private set; }

    public EstadoPersonal Estado { get; private set; }

    public Hotel Hotel { get; private set; }

    public ICollection<EmpleadoRole> EmpleadoRoles { get; set; } = new List<EmpleadoRole>();

    public ICollection<CodigoEmpleados> CodigoEmpleados { get; private set; } = new List<CodigoEmpleados>();

    public Empleado() : base(Guid.Empty) { }

    internal Empleado(
        Guid id,
        Hotel hotel,
        string nombres,
        string apellidos,
        decimal salario,
        DateOnly fechaNacimiento,
        string telefono,
        DateOnly fechaContratacion,
        string correoElectronico,
        string contraseña)
        : base(id)
    {
        Hotel = hotel;
        Nombres = nombres;
        Apellidos = apellidos;
        Salario = salario;
        FechaNacimiento = fechaNacimiento;
        Telefono = telefono;
        FechaContratacion = fechaContratacion;
        CorreoElectronico = new Email(correoElectronico);
        Contraseña = contraseña;
        Estado = EstadoPersonal.Activo;
    }

    public static Empleado Crear(
        Guid id,
        Hotel hotel,
        string nombre,
        string apellido,
        decimal salario,
        DateOnly fechaNacimiento,
        string telefono,
        DateOnly fechaContratacion,
        string correoElectronico,
        string contraseña)
    {
        var empleado = new Empleado(
            Guid.NewGuid(),
            hotel,
            nombre,
            apellido,
            salario,
            fechaNacimiento,
            telefono,
            fechaContratacion,
            correoElectronico,
            contraseña);

        return empleado;
    }

    public CodigoEmpleados AgregarCodigoEmpleado(Empleado empleado, Prefijo prefijo, Periodo periodo)
    {
        var codigoEmpleado = new CodigoEmpleados(
            Guid.NewGuid(),
            empleado, 
            prefijo, 
            periodo);

        return codigoEmpleado;
    }

    public void Actualizar(
        Hotel hotel,
        string nombres,
        string apellidos,
        decimal salario,
        DateOnly fechaNacimiento,
        string telefono,
        DateOnly fechaContratacion,
        string correoElectronico,
        string contraseña)
    {
        Hotel = hotel;
        Nombres = nombres;
        Apellidos = apellidos;
        Salario = salario;
        FechaNacimiento = fechaNacimiento;
        Telefono = telefono;
        FechaContratacion = fechaContratacion;
        CorreoElectronico = new Email(correoElectronico);
        Contraseña = contraseña;
    }

    public void AgregarRole(Role role)
    {
        EmpleadoRoles.Add(new EmpleadoRole(
            Guid.NewGuid(),
            role));
    }

    public void EliminarRoles(EmpleadoRole role)
    {
        EmpleadoRoles.Remove(role);  
    }

    public List<EmpleadoRole> ObtenerRoles()
    {
        return EmpleadoRoles.ToList();
    }
}