using Microsoft.Data.SqlClient;
using System.Net;
using System.Text.Json;

namespace TrainingCenterAPI.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IHostEnvironment _environment;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception on {Method} {Path}",
                    context.Request.Method, context.Request.Path);

                context.Response.ContentType = "application/json";

                var (statusCode, message) = MapException(ex);
                context.Response.StatusCode = statusCode;

                var payload = new
                {
                    status = statusCode,
                    message,
                    // Only leak exception details in Development.
                    detail = _environment.IsDevelopment() ? ex.ToString() : null
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
            }
        }

        private static (int StatusCode, string Message) MapException(Exception ex)
        {
            return ex switch
            {
                TrainingCenterBusinessLayer.Exceptions.BusinessValidationException =>
                    (StatusCode: (int)HttpStatusCode.Conflict,
                     Message: ex.Message),

                Microsoft.EntityFrameworkCore.DbUpdateException dbEx when dbEx.InnerException is SqlException =>
                    (StatusCode: (int)HttpStatusCode.Conflict,
                     Message: "The request could not be completed because it violates a data constraint (e.g. a duplicate email or invalid value)."),

                UnauthorizedAccessException =>
                    (StatusCode: (int)HttpStatusCode.Forbidden,
                     Message: "You do not have permission to perform this action."),

                _ =>
                    (StatusCode: (int)HttpStatusCode.InternalServerError,
                     Message: "An unexpected error occurred. Please try again later.")
            };
        }
    }

    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}
