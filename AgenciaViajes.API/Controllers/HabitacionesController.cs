using AgenciaViajes.API.Extensions;
using AgenciaViajes.Application.Habitaciones.Commands;
using AgenciaViajes.Application.Habitaciones.Queries;
using AgenciaViajes.Domain.Dtos.Habitacion;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgenciaViajes.API.Controllers
{
    [ApiController]
    [Route("api/")]
    [EnableRateLimiting("fixed")]
    public class HabitacionesController(ISender sender) : ControllerBase
    {
        [ProducesResponseType(typeof(Result<List<HabitacionesDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Produces("application/json")]
        [HttpGet("habitaciones")]
        public async Task<IResult> BuscarHabitacionDisponibleAsync([FromQuery] ParametrosBusquedaHabitacionDto dto)
        {
            var result = await sender.Send(new SearchHabitacionDisponibleQuery(dto));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }

        [ProducesResponseType(typeof(Result<HabitacionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(List<ValidationFailure>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPut("habitaciones/{id}")]
        public async Task<IResult> UpdateHabitacionAsync(Guid id, [FromBody] UpsertHabitacionDto dto)
        {
            var result = await sender.Send(new UpdateHabitacionCommand(id, dto));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }

        [ProducesResponseType(typeof(Result), StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPatch("habitaciones/desabilitar_habitacion/{id}")]
        public async Task<IResult> DesabilitarHabitacionAsync(Guid id)
        {
            var result = await sender.Send(new DisableHabitacionCommand(id));

            return result.IsSuccess ? Results.NoContent() : result.ToProblemDetails();
        }

        [ProducesResponseType(typeof(Result), StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPatch("habitaciones/habilitar_habitacion/{id}")]
        public async Task<IResult> HabilitarHabitacionAsync(Guid id)
        {
            var result = await sender.Send(new EnableHabitacionCommand(id));

            return result.IsSuccess ? Results.NoContent() : result.ToProblemDetails();
        }
    }
}
