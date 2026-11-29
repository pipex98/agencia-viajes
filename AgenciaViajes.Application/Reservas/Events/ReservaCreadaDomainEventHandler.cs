using AgenciaViajes.Application.Abstractions;
using AgenciaViajes.Domain.DomainEvents;
using AgenciaViajes.Domain.Dtos.Email;
using AgenciaViajes.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Reservas.Events
{
    public class ReservaCreadaDomainEventHandler(IHabitacionRepository habitacionRepository,
    IInvitadoRepository invitadoRepository, IEmailService emailService, 
    ILogger<ReservaCreadaDomainEventHandler> _logger, IConfiguration configuration) 
    : INotificationHandler<ReservaCreadaDomainEvent>
    {
        public async Task Handle(ReservaCreadaDomainEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Buscando datos del asesor con ID: {IdHabitacion}", notification.IdHabitacion);

            var asesor = await habitacionRepository.ObtenerDatosAsesorPorIdHabitacionAsync(notification.IdHabitacion);

            if (asesor is null)
            {
                _logger.LogWarning("No se encontraron datos del asesor con ID: {IdHabitacion}", notification.IdHabitacion);

                return;
            }

            _logger.LogInformation("Buscando datos del invitado con ID: {IdInvitado}", notification.IdInvitado);

            var invitado = await invitadoRepository.ObtenerDatosInvitadoPorId(notification.IdInvitado);

            if (invitado is null)
            {
                _logger.LogWarning("No se encontraron datos del invitado con ID: {IdInvitado}", notification.IdInvitado);

                return;
            }

            List<DestinatarioDto> destinatarios = new List<DestinatarioDto>();

            destinatarios.Add(new DestinatarioDto { Nombre = asesor.Nombre, Email = asesor.Email });

            destinatarios.Add(new DestinatarioDto { Nombre = invitado.Nombre, Email = invitado.Email });

            var mensaje = "Tu Reserva se ha completado satisfactoriamente";

            _logger.LogInformation("Enviando correo electrónico");

            await emailService.EnviarEmail(destinatarios, configuration["Mail:Subject"]!, mensaje);
        }
    }
}
