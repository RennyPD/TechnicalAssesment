using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;


namespace TechnicalAssesment.Api.Exceptions
{
    public class GlobalExceptionHandler: IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is ValidationException validationException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

                await httpContext.Response.WriteAsJsonAsync(new
                {
                    message = validationException.Message,
                    errors = validationException.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        message = e.ErrorMessage
                    })
                }, cancellationToken);

                return true;

            }
            await httpContext.Response.WriteAsJsonAsync(new
            {
               message = "An unexpected error occurred."
            }, cancellationToken);

            return true;
        }
    }
}
