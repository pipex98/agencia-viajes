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
    public record AddHotelCommand(UpsertHotelDto dto) : IRequest<Result<HotelDto>>;

    public class AddHotelCommandHandler(IHotelRepository hotelRepository, ICiudadRepository ciudadRepository, 
    IUnitOfWork unitOfWork, ILogger<AddHotelCommand> _logger, IValidator<UpsertHotelDto> _validator, IMapper _mapper)
    : IRequestHandler<AddHotelCommand, Result<HotelDto>>
    {
        public async Task<Result<HotelDto>> Handle(AddHotelCommand request, CancellationToken cancellationToken)
        {
            _validator.ValidateAndThrow(request.dto);

            _logger.LogInformation("Buscando ciudad con ID: {IdCiudad}", request.dto.IdCiudad);

            var ciudad = await ciudadRepository.ObtenerCiudadPorId(request.dto.IdCiudad);

            if (ciudad is null)
            {
                _logger.LogWarning("No se encontró la ciudad con ID: {IdCiudad}", request.dto.IdCiudad);

                return CiudadErrors.CiudadNoEncontrada(request.dto.IdCiudad);
            }

            var hotel = Hotel.Crear(
                Guid.NewGuid(),
                ciudad,
                request.dto.Nombre,
                request.dto.Direccion,
                request.dto.Descripcion
            );

            _logger.LogInformation("Agregando el objeto hotel al contexto de base de datos");

            hotelRepository.Crear(hotel);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Hotel creado exitosamente con el ID: {IdHotel}", hotel.Id);

            return _mapper.Map<HotelDto>(hotel);
        }
    }

}
