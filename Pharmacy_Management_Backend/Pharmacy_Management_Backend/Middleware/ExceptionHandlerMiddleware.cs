using System.Net;
using System.Text.Json;

namespace Pharmacy_Management_Backend.Middleware
{
    public class ExceptionHandlerMiddleware
    {
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;
        private readonly RequestDelegate _next;

        public ExceptionHandlerMiddleware(
            ILogger<ExceptionHandlerMiddleware> logger,
            RequestDelegate next)
        {
            _logger = logger;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                httpContext.Response.StatusCode =
                    (int)HttpStatusCode.InternalServerError;

                httpContext.Response.ContentType = "application/json";

                var errorResponse = new
                {
                    StatusCode = httpContext.Response.StatusCode,
                    Message = "Something went wrong. Please try again later."
                };

                await httpContext.Response.WriteAsync(
                    JsonSerializer.Serialize(errorResponse));
            }
        }
    }
}
