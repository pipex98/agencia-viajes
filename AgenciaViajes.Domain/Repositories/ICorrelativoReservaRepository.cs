using AgenciaViajes.Domain.Entities;

namespace AgenciaViajes.Domain.Repositories
{
    public interface ICorrelativoReservaRepository
    {
        public void InsertarActualizar(CorrelativoReserva contadorCorrelativoReserva);
    }
}
