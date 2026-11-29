using AgenciaViajes.API.Extensions;
using AgenciaViajes.Application.Habitaciones.Commands;
using AgenciaViajes.Application.Hoteles.Commands;
using AgenciaViajes.Domain.Dtos.Habitacion;
using AgenciaViajes.Domain.Dtos.Hotel;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgenciaViajes.API.Controllers
{
    [Route("api/")]
    [ApiController]
    [EnableRateLimiting("fixed")]
    public class HotelesController(ISender sender) : ControllerBase
    {
        [ProducesResponseType(typeof(Result<HotelDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(List<ValidationFailure>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Produces("application/json")]
        [HttpPost("hoteles")]
        public async Task<IResult> AddHotelAsync([FromBody] UpsertHotelDto dto)
        {
            var result = await sender.Send(new AddHotelCommand(dto));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }

        [ProducesResponseType(typeof(Result<HotelDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(List<ValidationFailure>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Produces("application/json")]
        [HttpPut("hoteles/{id}")]
        public async Task<IResult> UpdateHotelAsync(Guid id, [FromBody] UpsertHotelDto dto)
        {
            var result = await sender.Send(new UpdateHotelCommand(id, dto));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }

        [ProducesResponseType(typeof(Result), StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPatch("hoteles/desabilitar_hotel/{id}")]
        public async Task<IResult> DesabilitarHotelAsync(Guid id)
        {
            var result = await sender.Send(new DisableHotelCommand(id));

            return result.IsSuccess ? Results.NoContent() : result.ToProblemDetails();
        }

        [ProducesResponseType(typeof(Result), StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPatch("hoteles/habilitar_hotel/{id}")]
        public async Task<IResult> HabilitarHotelAsync(Guid id)
        {
            var result = await sender.Send(new EnableHotelCommand(id));

            return result.IsSuccess ? Results.NoContent() : result.ToProblemDetails();
        }

        [ProducesResponseType(typeof(Result<HabitacionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(List<ValidationFailure>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Produces("application/json")]
        [HttpPost("hoteles/asignar_habitacion")]
        public async Task<IResult> AsignarHabitacionAsync([FromBody] UpsertHabitacionDto dto)
        {
            var result = await sender.Send(new AssignHabitacionCommand(dto));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }
    }
}
