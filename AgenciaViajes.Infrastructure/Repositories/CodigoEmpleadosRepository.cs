using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Domain.ValueObjects;
using AgenciaViajes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgenciaViajes.Infrastructure.Repositories
{
    public class CodigoEmpleadosRepository(AppDbContext context) : ICodigoEmpleadosRepository
    {
        public void InsertarActualizar(CodigoEmpleados codigoEmpleado)
        {
            context.CodigoEmpleados.Upsert(codigoEmpleado)
                .On(c => new { c.Prefijo, c.Periodo })
                .WhenMatched(c => new CodigoEmpleados
                {
                    ValorActual = c.ValorActual + 1
                })
                .RunAsync();
        }

        public async Task<CodigoEmpleados?> ObtenerCodigoConEmpleado(Prefijo prefijo, Periodo periodo, int valorActual)
        {
            return await context.CodigoEmpleados
                .Include(c => c.Empleado)
                .Where(
                    c => c.Prefijo == prefijo 
                    && c.Periodo == periodo 
                    && c.ValorActual == valorActual
                )
                .FirstOrDefaultAsync();
        }
    }
}
