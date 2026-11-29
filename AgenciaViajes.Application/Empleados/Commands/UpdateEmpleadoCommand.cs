using AgenciaViajes.Application.Abstractions;
using AgenciaViajes.Domain.Dtos.Empleado;
using AgenciaViajes.Domain.Dtos.Personal;
using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Empleados.Commands
{
    public record UpdateEmpleadoCommand(Guid id, UpsertEmpleadoDto dto) : IRequest<Result<EmpleadoDto>>;

    public class UpdateEmpleadoCommandHandler(IPasswordHasherService passwordHasherService,
    IUnitOfWork unitOfWork, IEmpleadoRepository empleadoRepository, IHotelRepository hotelRepository,
    IRoleRepository roleRepository, IValidator<UpsertEmpleadoDto> _validator, 
    ILogger<UpdateEmpleadoCommand> _logger, IMapper _mapper) 
    : IRequestHandler<UpdateEmpleadoCommand, Result<EmpleadoDto>>
    {
        public async Task<Result<EmpleadoDto>> Handle(UpdateEmpleadoCommand request, CancellationToken cancellationToken)
        {
            _validator.ValidateAndThrow(request.dto);

            _logger.LogInformation("Buscando empleado con ID: {IdEmpleado}", request.id);

            var empleado = await empleadoRepository.ObtenerEmpleadoConRolesPorId(request.id);

            if (empleado == null)
            {
                _logger.LogWarning("No se encontró el empleado con ID: {IdEmpleado}", request.id);

                return EmpleadoErrors.EmpleadoNoEncontrado(request.id);
            }

            _logger.LogInformation("Buscando hotel con ID: {IdHotel}", request.dto.IdHotel);

            var hotel = await hotelRepository.ObtenerHotelPorId(request.dto.IdHotel);

            if (hotel is null)
            {
                _logger.LogWarning("No se encontró el hotel con ID: {IdHotel}", request.dto.IdHotel);

                return HotelErrors.HotelNoEncontrado(request.dto.IdHotel);
            }

            empleado.Actualizar(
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

            var roles = empleado.ObtenerRoles();

            foreach (var role in roles)
            {
                _logger.LogInformation("Eliminando role con ID: {IdRole}", role.Id);

                empleado.EliminarRoles(role);
            }

            var nuevosRoles = request.dto.Roles;

            foreach (var roleNuevo in nuevosRoles)
            {
                _logger.LogInformation("Buscando role con ID: {IdRole}", roleNuevo.Id);

                var role = await roleRepository.ObtenerRolePorId(roleNuevo.Id);

                if (role is null)
                {
                    _logger.LogWarning("No se encontró el rol con ID: {IdRole}", roleNuevo.Id);

                    return RoleErrors.RoleNoEncontrado(roleNuevo.Id);
                }

                _logger.LogInformation("Agregando role al empleado con ID: {IdEmpleado}", empleado.Id);

                empleado.AgregarRole(role);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Empleado actualizado exitosamente con el ID: {IdEmpleado}", empleado.Id);

            return _mapper.Map<EmpleadoDto>(empleado);
        }
    }
}
