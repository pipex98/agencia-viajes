using AgenciaViajes.Domain.Entities;

namespace AgenciaViajes.Domain.Repositories
{
    public interface ITipoHabitacionRepository
    {
        Task<TipoHabitacion?> ObtenerTipoHabitacionPorIdAsync(Guid id);

        void Crear(TipoHabitacion tipoHabitacion);
    }
}
