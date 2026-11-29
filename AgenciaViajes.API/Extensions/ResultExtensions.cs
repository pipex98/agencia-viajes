using AgenciaViajes.Domain.Enums;

namespace AgenciaViajes.API.Extensions
{
    public static class ResultExtensions
    {
        public static IResult ToProblemDetails(this Result result)
        {
            if (result.IsSuccess)
            {
                throw new InvalidOperationException(
                    "No se puede convertir un resultado de éxito en una respuesta de error.");
            }

            return Results.Problem(
                statusCode: result.Error?.TipoError switch
                {
                    TipoError.NotFound => StatusCodes.Status404NotFound,
                    _ => StatusCodes.Status500InternalServerError
                },
                title: result.Error?.Code,
                detail: result.Error?.Description);
        }
    }
}
