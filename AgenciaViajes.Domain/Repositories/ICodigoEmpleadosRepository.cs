using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.ValueObjects;

namespace AgenciaViajes.Domain.Repositories
{
    public interface ICodigoEmpleadosRepository
    {
        void InsertarActualizar(CodigoEmpleados codigoEmpleado);

        Task<CodigoEmpleados?> ObtenerCodigoConEmpleado(Prefijo prefijo, Periodo periodo, int valorActual);
    }
}
