using EmployeeManagementAPI.Exceptions;
using System.Net;
using System.Text.Json;

namespace EmployeeManagementAPI.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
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
                _logger.LogError(
                    ex,
                    "An unhandled exception occurred.");

                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            context.Response.ContentType =
                "application/json";

            var statusCode =
                exception switch
                {
                    BadRequestException =>
                        HttpStatusCode.BadRequest,

                    _ =>
                        HttpStatusCode.InternalServerError
                };

            context.Response.StatusCode =
                (int)statusCode;

            var response = new
            {
                statusCode = context.Response.StatusCode,
                message = exception.Message
            };

            var jsonResponse =
                JsonSerializer.Serialize(response);

            await context.Response.WriteAsync(
                jsonResponse);
        }
    }
}