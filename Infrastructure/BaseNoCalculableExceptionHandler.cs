using CalculoBasesAIE.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CalculoBasesAIE.Infrastructure
{
    // Convierte BaseNoCalculableException en una respuesta 422 con ProblemDetails,
    // para que el frontend pueda mostrar el motivo en lugar de un 500 genérico.
    public sealed class BaseNoCalculableExceptionHandler(ILogger<BaseNoCalculableExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not BaseNoCalculableException) return false;

            logger.LogWarning("Base no calculable en {Path}: {Motivo}", httpContext.Request.Path, exception.Message);

            httpContext.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status422UnprocessableEntity,
                Title = "La base no se puede calcular con estos datos",
                Detail = exception.Message
            }, cancellationToken);
            return true;
        }
    }
}
