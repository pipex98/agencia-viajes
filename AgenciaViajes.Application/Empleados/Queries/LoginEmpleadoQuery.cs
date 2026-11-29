using AgenciaViajes.Application.Abstractions;
using AgenciaViajes.Application.Utils;
using AgenciaViajes.Domain.Dtos.Empleado;
using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Empleados.Queries
{
    public record LoginEmpleadoQuery(LoginEmpleadoDto dto) : IRequest<Result<string>>;

    public class LoginEmpleadoHandler(ILogger<LoginEmpleadoHandler> _logger,
    IValidator<LoginEmpleadoDto> validator, ICodigoEmpleadosRepository codigoEmpleadosRepository,
    IJwtProvider jwtProvider, IPasswordHasherService passwordHasherService)
    : IRequestHandler<LoginEmpleadoQuery, Result<string>>
    {
        public async Task<Result<string>> Handle(LoginEmpleadoQuery request, CancellationToken cancellationToken)
        {
            validator.ValidateAndThrow(request.dto);

            _logger.LogInformation("Buscando empleado con código: {Codigo}", request.dto.CodigoEmpleado);

            string prefijo = request.dto.CodigoEmpleado.Substring(0, 4);
            string periodo = request.dto.CodigoEmpleado.Substring(4, 5);
            string correlativo = request.dto.CodigoEmpleado.Substring(10);

            var codigo = await codigoEmpleadosRepository.ObtenerCodigoConEmpleado(
                Prefijo.Crear(prefijo),
                Periodo.Crear(TimeZoneInfoUtils.ConvertTimeBySystemTimeZoneId()),
                int.Parse(correlativo)
            );

            if (codigo is null)
            {
                _logger.LogWarning("No se encontro empleado con codigo: {Codigo}", request.dto.CodigoEmpleado);

                return EmpleadoErrors.EmpleadoNoEncontrado(request.dto.CodigoEmpleado);
            }

            if (codigo.Empleado != null && passwordHasherService.Validate(request.dto.Contraseña, codigo.Empleado.Contraseña))
            {
                _logger.LogInformation("Creando token para el empleado: {Nombres} - {Apellidos}", codigo.Empleado.Nombres, codigo.Empleado.Apellidos);

                return await jwtProvider.Create(codigo.Empleado.Id, codigo.Empleado.CorreoElectronico);
            }

            _logger.LogWarning("Codigo o clave invalidos");

            return EmpleadoErrors.EmpleadoNoAutenticado();
        }
    }

}
