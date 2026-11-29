using AgenciaViajes.Application.Abstractions;
using AgenciaViajes.Domain.Dtos.Invitado;
using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Invitados.Queries
{
    public record LoginInvitadoQuery(LoginInvitadoDto dto) : IRequest<Result<string>>;

    public class LoginInvitadoQueryHandler(IInvitadoRepository invitadoRepository,
    IPasswordHasherService passwordHasherService, IJwtProvider jwtProvider,
    ILogger<LoginInvitadoQuery> _logger, IValidator<LoginInvitadoDto> validator) 
    : IRequestHandler<LoginInvitadoQuery, Result<string>>
    {
        public async Task<Result<string>> Handle(LoginInvitadoQuery request, CancellationToken cancellationToken)
        {
            validator.ValidateAndThrow(request.dto);

            _logger.LogInformation("Buscando invitado por correo electrónico: {CorreoElectronico}", request.dto.CorreoElectronico);

            var invitado = await invitadoRepository.ObtenerInvitadoPorCorreoElectronicoAsync(new Email(request.dto.CorreoElectronico));

            if (invitado is null)
            {
                _logger.LogWarning("No se encontro invitado con correo electronico: {CorreoElectronico}", request.dto.CorreoElectronico);

                return InvitadoErrors.InvitadoNoEncontrado(request.dto.CorreoElectronico);
            }

            if (invitado != null && passwordHasherService.Validate(request.dto.Contraseña, invitado.Contraseña))
            {
                _logger.LogInformation("Creando token para el invitado: {Nombres} - {Apellidos}", invitado.Nombres, invitado.Apellidos);

                return await jwtProvider.Create(invitado.Id, invitado.CorreoElectronico);
            }

            _logger.LogWarning("Usuario o clave invalidos");

            return InvitadoErrors.InvitadoNoAutenticado();
        }
    }
}
