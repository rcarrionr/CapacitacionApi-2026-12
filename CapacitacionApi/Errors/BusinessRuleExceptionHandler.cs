using Microsoft.AspNetCore.Diagnostics;

namespace CapacitacionApi.Errors
{
    // Convierte las reglas de negocio en respuestas ProblemDetails con el código HTTP indicado.
    public class BusinessRuleExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not BusinessRuleException businessException)
            {
                return false;
            }

            await Results.Problem(detail: businessException.Message, statusCode: businessException.StatusCode)
                .ExecuteAsync(httpContext);
            return true;
        }
    }
}
