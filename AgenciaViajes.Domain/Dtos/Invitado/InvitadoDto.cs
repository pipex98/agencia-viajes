using AgenciaViajes.Domain.Dtos.Genero;
using AgenciaViajes.Domain.Dtos.TipoDocumento;

namespace AgenciaViajes.Domain.Dtos.Invitado
{
    public class InvitadoDto
    {
        public Guid Id { get; set; }

        public string Nombres { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public DateOnly FechaNacimiento { get; set; }

        public string Direccion { get; private set; } = string.Empty;

        public string Telefono { get; private set; } = string.Empty;

        public string CorreoElectronico { get; private set; } = string.Empty;

        public string Contraseña { get; private set; } = string.Empty;

        public GeneroDto? Genero { get; private set; }

        public TipoDocumentoDto? TipoDocumento { get; private set; }
    }
}
