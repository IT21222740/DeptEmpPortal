using Application.Common.Exceptions;
using Application.Common.Models;
using System.Net;
using System.Text.Json;

namespace API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation error occurred. Path: {Path}", context.Request.Path);
                await WriteResponseAsync(context, HttpStatusCode.BadRequest,
                    ApiResponse<object>.FailResponse(ex.Message, ex.Errors));
            }
            catch (NotFoundException ex)
            {
                _logger.LogWarning(ex, "Resource not found. Path: {Path}", context.Request.Path);
                await WriteResponseAsync(context, HttpStatusCode.NotFound,
                    ApiResponse<object>.FailResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred. Path: {Path}", context.Request.Path);
                await WriteResponseAsync(context, HttpStatusCode.InternalServerError,
                    ApiResponse<object>.FailResponse("An unexpected error occurred."));
            }
        }

        private static async Task WriteResponseAsync(HttpContext context, HttpStatusCode statusCode, object response)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }
    }
}
