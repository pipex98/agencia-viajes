using AgenciaViajes.Domain.Entities;

namespace AgenciaViajes.Domain.Repositories
{
    public interface IGeneroRepository
    {
        Task<Genero?> ObtenerGeneroPorIdAsync(Guid id);
    }
}
