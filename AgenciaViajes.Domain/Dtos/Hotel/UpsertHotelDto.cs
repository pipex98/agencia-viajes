namespace AgenciaViajes.Domain.Dtos.Hotel
{
    public class UpsertHotelDto
    {
        public Guid IdEmpleado { get; set; }

        public Guid IdCiudad { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Direccion { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;
    }
}
