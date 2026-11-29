using AgenciaViajes.API.Extensions;
using AgenciaViajes.Application.TipoHabitaciones.Commands;
using AgenciaViajes.Domain.Dtos.TipoHabitacion;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AgenciaViajes.API.Controllers
{
    [Route("api/")]
    [ApiController]
    public class TipoHabitacionesController(ISender sender) : ControllerBase
    {
        [ProducesResponseType(typeof(Result<TipoHabitacionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(List<ValidationFailure>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Produces("application/json")]
        [HttpPost("tipo_habitaciones")]
        public async Task<IResult> AddTipoHabitacionAsync([FromBody] UpsertTipoHabitacionDto dto)
        {
            var result = await sender.Send(new AddTipoHabitacionCommand(dto));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }

        [ProducesResponseType(typeof(Result<TipoHabitacionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(List<ValidationFailure>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPut("tipo_habitaciones/{id}")]
        public async Task<IResult> UpdateTipoHabitacionAsync(Guid id, [FromBody] UpsertTipoHabitacionDto dto)
        {
            var result = await sender.Send(new UpdateTipoHabitacionCommand(id, dto));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }
    }
}
