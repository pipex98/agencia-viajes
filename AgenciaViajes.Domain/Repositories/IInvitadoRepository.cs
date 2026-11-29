using AgenciaViajes.Domain.Dtos.Email;
using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.ValueObjects;

namespace AgenciaViajes.Domain.Repositories
{
    public interface IInvitadoRepository
    {
        Task<Invitado?> ObtenerInvitadoPorIdAsync(Guid id);

        Task<Invitado?> ObtenerInvitadoPorCorreoElectronicoAsync(Email correoElectronico);

        Task<DestinatarioDto?> ObtenerDatosInvitadoPorId(Guid id);

        void Crear(Invitado invitado);
    }
}
