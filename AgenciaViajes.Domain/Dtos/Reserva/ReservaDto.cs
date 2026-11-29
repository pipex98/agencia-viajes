using AgenciaViajes.Domain.Dtos.DetalleReserva;
using AgenciaViajes.Domain.Dtos.Habitacion;
using AgenciaViajes.Domain.Dtos.Invitado;

namespace AgenciaViajes.Domain.Dtos.Reserva
{
    public class ReservaDto
    {
        public Guid Id { get; set; }

        public string CorrelativoReserva { get; set; } = string.Empty;

        public DateTime FechaReserva { get; set; }

        public DateTime FechaIngreso { get; set; }

        public DateTime FechaSalida { get; set; }

        public string ContactoEmergencia { get; set; } = string.Empty;

        public decimal Subtotal { get; set; }

        public decimal Total { get; set; }

        public HabitacionDto? Habitacion { get; set; }

        public InvitadoDto? Invitado { get; set; }

        public List<DetalleReservaDto>? DetalleReserva { get; set; }

        public string Estado { get; private set; } = string.Empty;
    }
}
