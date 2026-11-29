using AgenciaViajes.Domain.Dtos.Role;

namespace AgenciaViajes.Domain.Dtos.Personal
{
    public class UpsertEmpleadoDto
    {
        public Guid IdHotel { get; set; }

        public string Nombres { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public decimal Salario { get; set; }

        public DateOnly FechaNacimiento { get; set; }

        public string Telefono { get; set; } = string.Empty;

        public DateOnly FechaContratacion { get; set; }

        public string CorreoElectronico { get; set; } = string.Empty;

        public string Contraseña { get; set; } = string.Empty;

        public List<UpsertRoleDto> Roles { get; set; } = new List<UpsertRoleDto>();
    }
}
