using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgenciaViajes.Infrastructure.Repositories
{
    public class CorrelativoReservaRepository(AppDbContext context) : ICorrelativoReservaRepository
    {
        public void InsertarActualizar(CorrelativoReserva correlativoReserva)
        {
            context.CorrelativoReservas.Upsert(correlativoReserva)
                .On(c => new { c.Prefijo, c.Periodo })
                .WhenMatched(c => new CorrelativoReserva
                {
                    ValorActual = c.ValorActual + 1
                })
                .RunAsync();
        }
    }
}
