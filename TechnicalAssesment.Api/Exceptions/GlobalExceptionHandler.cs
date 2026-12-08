using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;


namespace TechnicalAssesment.Api.Exceptions
{
    public class GlobalExceptionHandler: IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }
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
            if (exception is UnauthorizedAccessException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    message = "Unauthorized access."
                }, cancellationToken);
                return true;
            }

            if (exception is HttpRequestException)
            {
                httpContext.Response.StatusCode =
                    StatusCodes.Status502BadGateway;

                _logger.LogError(
                    exception,
                    "An error occurred while communicating with the external API.");

                await httpContext.Response.WriteAsJsonAsync(new
                {
                    message = "An error occurred while communicating with the external API."
                }, cancellationToken);

                return true;
            }

            _logger.LogError(
               exception,
               "An unexpected error occurred.");

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(new
            {
                message = "An unexpected error occurred."
            }, cancellationToken);

           

            return true;
        }
    }
}
