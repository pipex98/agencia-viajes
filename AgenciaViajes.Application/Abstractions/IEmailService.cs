using AgenciaViajes.Domain.Dtos.Email;

namespace AgenciaViajes.Application.Abstractions
{
    public interface IEmailService
    {
        Task EnviarEmail(List<DestinatarioDto> destinatarios, string asunto, string cuerpo);
    }
}
