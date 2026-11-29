namespace AgenciaViajes.Domain.Dtos.Invitado
{
    public class AddInvitadoDto
    {
        public Guid IdTipoDocumento { get; set; }

        public Guid IdGenero { get; set; }

        public string Nombres { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public DateOnly FechaNacimiento { get; set; }

        public string CorreoElectronico { get; set; } = string.Empty;

        public string Contraseña { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;
    }
}
