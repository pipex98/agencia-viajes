using AgenciaViajes.Domain.Dtos.Email;
using AgenciaViajes.Domain.Dtos.Habitacion;
using AgenciaViajes.Domain.Entities;

namespace AgenciaViajes.Domain.Repositories
{
    public interface IHabitacionRepository
    {
        Task<List<HabitacionesDto>> ObtenerHabitacionesDisponibles(ParametrosBusquedaHabitacionDto dto, int diasEstancia);

        Task<Habitacion?> ObtenerHabitacionPorIdAsync(Guid id);

        Task<DestinatarioDto?> ObtenerDatosAsesorPorIdHabitacionAsync(Guid id);

        void Crear(Habitacion habitacion);

    }
}
