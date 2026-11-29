using AgenciaViajes.API.Extensions;
using AgenciaViajes.Application.Empleados.Commands;
using AgenciaViajes.Domain.Dtos.Empleado;
using AgenciaViajes.Domain.Dtos.Personal;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AgenciaViajes.API.Controllers
{
    [Route("api/")]
    [ApiController]
    public class EmpleadosController(ISender sender) : ControllerBase
    {
        [ProducesResponseType(typeof(Result<EmpleadoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(List<ValidationFailure>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Produces("application/json")]
        [HttpPost("empleados")]
        public async Task<IResult> AddEmpleadoAsync([FromBody] UpsertEmpleadoDto dto)
        {
            var result = await sender.Send(new AddEmpleadoCommand(dto));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }

        [ProducesResponseType(typeof(Result<EmpleadoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(List<ValidationFailure>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Produces("application/json")]
        [HttpPut("empleados/{id}")]
        public async Task<IResult> UpdateEmpleadoAsync(Guid id, [FromBody] UpsertEmpleadoDto dto)
        {
            var result = await sender.Send(new UpdateEmpleadoCommand(id, dto));

            return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
        }
    }
}
