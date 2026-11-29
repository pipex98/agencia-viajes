using AgenciaViajes.Domain.Dtos.DetalleReserva;

namespace AgenciaViajes.Domain.Dtos.Reserva
{
    public class ReservacionesDto
    {
        public string CodigoCorrelativo { get; set; } = string.Empty;

        public DateOnly FechaIngreso { get; set; }

        public DateOnly FechaSalida { get; set; }

        public string Hotel { get; set; } = string.Empty;

        public string NombreCliente { get; set; } = string.Empty;

        public DateOnly FechaReserva { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Total { get; set; }

        public string Estado { get; set; } = string.Empty;

        public List<DetalleReservaDto> DetalleReserva { get; set; } = new List<DetalleReservaDto>();
    }
}
