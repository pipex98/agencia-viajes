using AgenciaViajes.Application.Abstractions;
using AgenciaViajes.Application.Utils;
using AgenciaViajes.Domain.Dtos.Empleado;
using AgenciaViajes.Domain.Dtos.Personal;
using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Domain.ValueObjects;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Empleados.Commands
{
    public record AddEmpleadoCommand(UpsertEmpleadoDto dto) : IRequest<Result<EmpleadoDto>>;

    public class AddEmpleadoCommandHandler(IEmpleadoRepository empleadoRepository,
    IHotelRepository hotelRepository, IUnitOfWork unitOfWork, IRoleRepository roleRepository,
    ICodigoEmpleadosRepository codigoEmpleadosRepository, IPasswordHasherService passwordHasherService, 
    ILogger<AddEmpleadoCommand> _logger, IValidator<UpsertEmpleadoDto> _validator, IMapper _mapper) 
    : IRequestHandler<AddEmpleadoCommand, Result<EmpleadoDto>>
    {
        public async Task<Result<EmpleadoDto>> Handle(AddEmpleadoCommand request, CancellationToken cancellationToken)
        {
            _validator.ValidateAndThrow(request.dto);

            _logger.LogInformation("Buscando el hotel con ID: {IdHotel}", request.dto.IdHotel);

            var hotel = await hotelRepository.ObtenerHotelPorId(request.dto.IdHotel);

            if (hotel is null)
            {
                _logger.LogWarning("No se encontró el hotel con ID: {IdHotel}", request.dto.IdHotel);

                return HotelErrors.HotelNoEncontrado(request.dto.IdHotel);
            }

            var empleado = Empleado.Crear(
                Guid.NewGuid(),
                hotel,
                request.dto.Nombres,
                request.dto.Apellidos,
                request.dto.Salario,
                request.dto.FechaNacimiento,
                request.dto.Telefono,
                request.dto.FechaContratacion,
                request.dto.CorreoElectronico,
                passwordHasherService.Hash(request.dto.Contraseña)
            );

            var codigoEmpleados = empleado.AgregarCodigoEmpleado(
                empleado,
                Prefijo.Crear("EMP-"),
                Periodo.Crear(TimeZoneInfoUtils.ConvertTimeBySystemTimeZoneId())
            );

            codigoEmpleadosRepository.InsertarActualizar(codigoEmpleados);

            foreach (var rol in request.dto.Roles)
            {
                var role = await roleRepository.ObtenerRolePorId(rol.Id);

                if (role is null)
                {
                    _logger.LogWarning("No se encontró el rol con ID: {IdRole}", rol.Id);

                    return RoleErrors.RoleNoEncontrado(rol.Id);
                }

                _logger.LogWarning("Agregando role al empleado con ID: {IdEmpleado}", empleado.Id);

                empleado.AgregarRole(role);
            }

            _logger.LogInformation("Agregando el objeto empleado al contexto de base de datos");

            empleadoRepository.Crear(empleado);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Empleado creado exitosamente con el ID: {IdEmpleado}", empleado.Id);

            return _mapper.Map<EmpleadoDto>(empleado);
        }
    }
}
