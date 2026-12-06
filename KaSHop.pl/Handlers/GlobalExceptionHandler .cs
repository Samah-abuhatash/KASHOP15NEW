using Microsoft.AspNetCore.Diagnostics;

namespace KaSHop.pl.Handlers
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        // Logger
        private readonly ILogger<GlobalExceptionHandler> _logger;

        // Constructor - Dependency Injection
        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        // Handle Unhandled Exceptions
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            // Log Exception Details
            _logger.LogError(
                exception,
                "Unexpected error occurred on {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path);

            // Set HTTP Status Code (500)
            httpContext.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            // Return JSON Error Response
            await httpContext.Response.WriteAsJsonAsync(
                new
                {
                    errors = new[]
                    {
                        "An unexpected error occurred, please try again later"
                    }
                },
                cancellationToken);

            // Exception Handled Successfully
            return true;
        }
    }
}