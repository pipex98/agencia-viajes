using AgenciaViajes.Domain.Dtos.DetalleReserva;

namespace AgenciaViajes.Domain.Dtos.Reserva
{
    public class AddReservaDto
    {
        public Guid IdInvitado { get; set; }

        public Guid IdHabitacion { get; set; }

        public DateTime FechaIngreso { get; set; }

        public DateTime FechaSalida { get; set; }

        public string ContactoEmergencia { get; set; } = string.Empty;

        public List<AddDetalleReservaDto> DetalleReservas { get; set; } = new List<AddDetalleReservaDto>();
    }
}
