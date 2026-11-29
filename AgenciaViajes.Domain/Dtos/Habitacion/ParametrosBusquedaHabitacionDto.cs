namespace AgenciaViajes.Domain.Dtos.Habitacion
{
    public class ParametrosBusquedaHabitacionDto
    {
        public string? CiudadDestino { get; set; }

        public DateTime FechaIngreso { get; set; }

        public DateTime FechaSalida { get; set; }

        public int Capacidad { get; set; }

    }
}
