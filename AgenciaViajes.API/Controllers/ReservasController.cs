using AgenciaViajes.API.Extensions;
using AgenciaViajes.Application.Reservas.Commands;
using AgenciaViajes.Application.Reservas.Queries;
using AgenciaViajes.Domain.Dtos.Reserva;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgenciaViajes.API.Controllers
{
    [Route("api/")]
    [ApiController]
    public class ReservasController(ISender sender) : ControllerBase
    {
        [ProducesResponseType(typeof(Result<ReservaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(List<ValidationFailure>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Produces("application/json")]
        [HttpPost("reservas")]
        [Authorize(Roles = "Invitado, Asesor")]
        public async Task<IResult> ReservarAsync([FromBody] AddReservaDto dto)
        {
            var result = await sender.Send(new AddReservaCommand(dto));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }

        [ProducesResponseType(typeof(Result<List<ReservacionesDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Produces("application/json")]
        [HttpGet("reservas/{id_invitado}")]
        public async Task<IResult> ObtenerReservacionesPorIdInvitadoAsync(Guid id_invitado)
        {
            var result = await sender.Send(new ObtenerReservacionesPorIdInvitadoQuery(id_invitado));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }
    }
}
