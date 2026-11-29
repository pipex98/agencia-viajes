using AgenciaViajes.Domain.Dtos.Hotel;
using AgenciaViajes.Domain.Dtos.TipoHabitacion;
using AgenciaViajes.Domain.Enums;

namespace AgenciaViajes.Domain.Dtos.Habitacion
{
    public class HabitacionDto
    {
        public Guid Id { get; set; }

        public HotelDto? Hotel { get; set; }

        public TipoHabitacionDto? TipoHabitacion { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}
