using AgenciaViajes.Domain.Entities;

namespace AgenciaViajes.Domain.Repositories
{
    public interface ICiudadRepository
    {
        Task<Ciudad?> ObtenerCiudadPorId(Guid id);
    }
}
