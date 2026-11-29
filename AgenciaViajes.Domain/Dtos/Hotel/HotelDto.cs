using AgenciaViajes.Domain.Dtos.Ciudad;

namespace AgenciaViajes.Domain.Dtos.Hotel
{
    public class HotelDto
    {
        public Guid Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Direccion { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public CiudadDto? Ciudad { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}
