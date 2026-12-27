
using Microsoft.EntityFrameworkCore;

namespace SmartShift.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                if (context.Response.HasStarted)
                    throw;

                _logger.LogError(ex, "An unhandled exception occurred.");

                var statusCode = ex switch
                {
                    UnauthorizedAccessException =>
                        StatusCodes.Status401Unauthorized,

                    KeyNotFoundException =>
                        StatusCodes.Status404NotFound,

                    ArgumentException =>
                        StatusCodes.Status400BadRequest,

                    InvalidOperationException =>
                        StatusCodes.Status409Conflict,

                    DbUpdateException =>
                        StatusCodes.Status500InternalServerError,

                    _ => StatusCodes.Status500InternalServerError
                };

                context.Response.Clear();
                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/json";

                var response = new
                {
                    message = statusCode == 500
                        ? "An unexpected error occurred. Please try again later."
                        : ex.Message
                };

                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}
