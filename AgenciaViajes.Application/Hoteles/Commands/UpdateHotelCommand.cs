using AgenciaViajes.Domain.Abstractions;
using AgenciaViajes.Domain.Dtos.Hotel;
using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Errors;
using AgenciaViajes.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenciaViajes.Application.Hoteles.Commands
{
    public record UpdateHotelCommand(Guid id, UpsertHotelDto dto) : IRequest<Result<HotelDto>>;

    public class UpdateHotelCommandHandler(IHotelRepository hotelRepository,
    ICiudadRepository ciudadRepository, IUnitOfWork unitOfWork, ILogger<UpdateHotelCommand> _logger,
    IValidator<UpsertHotelDto> _validator, IMapper _mapper) 
    : IRequestHandler<UpdateHotelCommand, Result<HotelDto>>
    {
        public async Task<Result<HotelDto>> Handle(UpdateHotelCommand request, CancellationToken cancellationToken)
        {
            _validator.ValidateAndThrow(request.dto);

            _logger.LogInformation("Buscando hotel con ID: {IdHotel}", request.id);

            var hotel = await hotelRepository.ObtenerHotelPorId(request.id);

            if (hotel is null)
            {
                _logger.LogWarning("No se encontró el hotel con ID: {IdHotel}", request.id);

                return HotelErrors.HotelNoEncontrado(request.id);
            }

            _logger.LogInformation("Buscando ciudad con ID: {IdCiudad}", request.dto.IdCiudad);

            var ciudad = await ciudadRepository.ObtenerCiudadPorId(request.dto.IdCiudad);

            if (ciudad is null)
            {
                _logger.LogWarning("No se encontró la ciudad con ID: {IdCiudad}", request.dto.IdCiudad);

                return CiudadErrors.CiudadNoEncontrada(request.dto.IdCiudad);
            }

            hotel.Actualizar(
                ciudad,
                request.dto.Nombre,
                request.dto.Direccion,
                request.dto.Descripcion
            );

            await unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Hotel actualizado exitosamente con el ID: {IdHotel}", hotel.Id);

            return _mapper.Map<HotelDto>(hotel);
        }
    }
}
