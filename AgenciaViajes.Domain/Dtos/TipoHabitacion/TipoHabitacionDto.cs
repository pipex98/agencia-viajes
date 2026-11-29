namespace AgenciaViajes.Domain.Dtos.TipoHabitacion
{
    public class TipoHabitacionDto
    {
        public Guid Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public decimal PrecioNoche { get; set; }

        public int Capacidad { get; set; }
    }
}
