using AgenciaViajes.Application.Utils;
using AgenciaViajes.Domain.Dtos.Reserva;
using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Domain.ValueObjects;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Reservas.Commands
{
    public record AddReservaCommand(AddReservaDto dto) : IRequest<Result<ReservaDto>>;

    public class AddReservaCommandHandler(IReservaRepository reservaRepository,
    IHabitacionRepository habitacionRepository, ILogger<AddReservaCommand> _logger,
    IInvitadoRepository invitadoRepository, ICorrelativoReservaRepository correlativoReservaRepository,
    IUnitOfWork unitOfWork, IValidator<AddReservaDto> _validator, IMapper _mapper) 
    : IRequestHandler<AddReservaCommand, Result<ReservaDto>>
    {
        public async Task<Result<ReservaDto>> Handle(AddReservaCommand request, CancellationToken cancellationToken)
        {
            _validator.ValidateAndThrow(request.dto);

            _logger.LogInformation("Buscando habitación con ID: {IdHabitacion}", request.dto.IdHabitacion);

            var habitacion = await habitacionRepository.ObtenerHabitacionPorIdAsync(request.dto.IdHabitacion);

            if (habitacion is null)
            {
                _logger.LogWarning("No se encontró la habitación con ID: {IdHabitacion}", request.dto.IdHabitacion);

                return HabitacionErrors.HabitacionNoEncontrada(request.dto.IdHabitacion);
            }

            _logger.LogInformation("Buscando invitado con ID: {IdInvitado}", request.dto.IdInvitado);

            var invitado = await invitadoRepository.ObtenerInvitadoPorIdAsync(request.dto.IdInvitado);

            if (invitado == null)
            {
                _logger.LogWarning("No se encontró el invitado con ID: {IdInvitado}", request.dto.IdInvitado);

                return InvitadoErrors.InvitadoNoEncontrado(request.dto.IdInvitado);
            }

            habitacion.Reservar();

            await unitOfWork.SaveChangesAsync();

            var reserva = Reserva.Crear(
                Guid.NewGuid(),
                habitacion,
                invitado,
                request.dto.FechaIngreso,
                request.dto.FechaSalida,
                request.dto.ContactoEmergencia
            );

            foreach (var item in request.dto.DetalleReservas)
            {
                reserva.AgregarDetalle(
                    item.Concepto, item.Cantidad, item.PrecioUnitario
                );

                _logger.LogInformation("Agregando detalle a la reserva con ID: {IdReserva}", reserva.Id);
            }

            reserva.CalcularSubtotal();

            _logger.LogInformation("Subtotal calculado de la reserva: {Subtotal}", reserva.Subtotal);

            reserva.CalcularTotal();

            _logger.LogInformation("Total calculado de la reserva: {Total}", reserva.Total);

            var montoComision = reserva.AgregarComision(reserva.Total.Cantidad);

            _logger.LogInformation("Comision calculada de la reserva: {MontoComision}", montoComision);

            reservaRepository.Crear(reserva);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Reserva creada exitosamente con el ID: {IdReserva}", reserva.Id);

            var correlativoReserva = reserva.GenerarCodigoCorrelativo(
                reserva, 
                Prefijo.Crear("RES-"), 
                Periodo.Crear(TimeZoneInfoUtils.ConvertTimeBySystemTimeZoneId())
            );

            _logger.LogInformation("Generando código correlativo para la reserva con ID: {IdReserva}", reserva.Id);

            correlativoReservaRepository.InsertarActualizar(correlativoReserva);

            _logger.LogInformation("Código correlativo creado exitosamente para la reserva con ID: {IdReserva}", reserva.Id);

            return _mapper.Map<ReservaDto>(reserva);
        }
    }
}

