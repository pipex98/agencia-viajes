using AgenciaViajes.API.Extensions;
using AgenciaViajes.Application.Empleados.Queries;
using AgenciaViajes.Application.Invitados.Queries;
using AgenciaViajes.Domain.Dtos.Empleado;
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
    public class AuthController(ISender sender) : ControllerBase
    {
        [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(List<ValidationFailure>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPost("auth/login_empleado")]
        public async Task<IResult> LoginEmpleadoAsync([FromBody] LoginEmpleadoDto dto)
        {
            var result = await sender.Send(new LoginEmpleadoQuery(dto));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }

        [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(List<ValidationFailure>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPost("auth/login_invitado")]
        public async Task<IResult> LoginInvitadoAsync([FromBody] LoginInvitadoDto dto)
        {
            var result = await sender.Send(new LoginInvitadoQuery(dto));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }
    }
}
