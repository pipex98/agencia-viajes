using AgenciaViajes.Domain.Dtos.Email;
using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Domain.ValueObjects;
using AgenciaViajes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Infrastructure.Repositories
{
    public class InvitadoRepository(AppDbContext dbContext): IInvitadoRepository
    {
        public async Task<Invitado?> ObtenerInvitadoPorCorreoElectronicoAsync(Email correoElectronico)
        {
            return await dbContext.Invitados.AsNoTracking().FirstOrDefaultAsync(x => x.CorreoElectronico == correoElectronico);
        }

        public async Task<Invitado?> ObtenerInvitadoPorIdAsync(Guid id)
        {
            return await dbContext.Invitados.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<DestinatarioDto?> ObtenerDatosInvitadoPorId(Guid id)
        {
            return await dbContext.Invitados.AsNoTracking()
                .Where(h => h.Id == id)
                .Select(h => new DestinatarioDto
                {
                    Nombre = h.Nombres + " " + h.Apellidos,
                    Email = h.CorreoElectronico.Value
                })
                .FirstOrDefaultAsync();
        }

        public void Crear(Invitado invitado)
        {
            dbContext.Invitados.Add(invitado);
        }
    }
}
