namespace AgenciaViajes.Domain.Dtos.Habitacion
{
    public class HabitacionesDto
    {
        public string Ciudad { get; set; } = string.Empty;

        public string Hotel { get; set; } = string.Empty;

        public string TipoHabitacion { get; set; } = string.Empty;

        public int Capacidad { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Impuestos { get; set; }

        public decimal Total { get; set; }

    }
}
