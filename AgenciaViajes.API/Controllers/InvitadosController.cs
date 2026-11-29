using AgenciaViajes.API.Extensions;
using AgenciaViajes.Application.Invitados.Commands;
using AgenciaViajes.Domain.Dtos.Invitado;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgenciaViajes.API.Controllers
{
    [Route("api/")]
    [ApiController]
    [EnableRateLimiting("fixed")]

    public class InvitadosController(ISender sender) : ControllerBase
    {
        [ProducesResponseType(typeof(Result<InvitadoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(List<ValidationFailure>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Produces("application/json")]
        [HttpPost("invitados")]
        public async Task<IResult> AddInvitadoAsync([FromBody] AddInvitadoDto dto)
        {
            var result = await sender.Send(new AddInvitadoCommand(dto));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }
    }
}
