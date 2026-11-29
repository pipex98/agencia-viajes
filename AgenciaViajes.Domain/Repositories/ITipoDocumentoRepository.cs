using AgenciaViajes.Domain.Entities;

namespace AgenciaViajes.Domain.Repositories
{
    public interface ITipoDocumentoRepository
    {
        Task<TipoDocumento?> ObtenerTipoDocumentoPorIdAsync(Guid id);
    }
}
