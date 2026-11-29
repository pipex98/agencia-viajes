using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgenciaViajes.Infrastructure.Repositories
{
    public class TipoDocumentoRepository(AppDbContext dbContext) : ITipoDocumentoRepository
    {
        public async Task<TipoDocumento?> ObtenerTipoDocumentoPorIdAsync(Guid id)
        {
            return await dbContext.TipoDocumentos.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
