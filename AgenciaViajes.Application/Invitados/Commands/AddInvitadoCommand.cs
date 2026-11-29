using AgenciaViajes.Application.Abstractions;
using AgenciaViajes.Domain.Dtos.Invitado;
using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Invitados.Commands
{
    public record AddInvitadoCommand(AddInvitadoDto dto) : IRequest<Result<InvitadoDto>>;

    public class AddInvitadoCommandHandler(IInvitadoRepository invitadoRepository,
    ITipoDocumentoRepository tipoDocumentoRepository, IGeneroRepository generoRepository,
    IPasswordHasherService passwordHasherService, IUnitOfWork unitOfWork, 
    ILogger<AddInvitadoCommand> _logger, IValidator<AddInvitadoDto> _validator, IMapper _mapper) 
    : IRequestHandler<AddInvitadoCommand, Result<InvitadoDto>>
    {
        public async Task<Result<InvitadoDto>> Handle(AddInvitadoCommand request, CancellationToken cancellationToken)
        {
            _validator.ValidateAndThrow(request.dto);

            _logger.LogInformation("Buscando tipo de documento con ID: {IdTipoDocumento}", request.dto.IdTipoDocumento);

            var tipoDocumento = await tipoDocumentoRepository.ObtenerTipoDocumentoPorIdAsync(request.dto.IdTipoDocumento);

            if (tipoDocumento is null)
            {
                _logger.LogWarning("No se encontró el tipo de documento con ID: {IdTipoDocumento}", request.dto.IdTipoDocumento);

                return TipoHabitacionErrors.TipoHabitacionNoEncontrada(request.dto.IdTipoDocumento);
            }

            _logger.LogInformation("Buscando género con ID: {IdGenero}", request.dto.IdGenero);

            var genero = await generoRepository.ObtenerGeneroPorIdAsync(request.dto.IdGenero);

            if (genero is null)
            {
                _logger.LogWarning("No se encontró el género con ID: {IdGenero}", request.dto.IdGenero);

                return GeneroErrors.GeneroNoEncontrado(request.dto.IdGenero);
            }

            var invitado = Invitado.Crear(
                Guid.NewGuid(),
                genero,
                tipoDocumento,
                request.dto.Nombres,
                request.dto.Apellidos,
                request.dto.FechaNacimiento,
                request.dto.CorreoElectronico,
                passwordHasherService.Hash(request.dto.Contraseña),
                request.dto.Telefono
            );

            _logger.LogInformation("Agregando el objeto invitado al contexto de la base de datos");

            invitadoRepository.Crear(invitado);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Invitado creado exitosamente con el ID: {IdInvitado}", invitado.Id);

            return _mapper.Map<InvitadoDto>(invitado);
        }
    }

}
