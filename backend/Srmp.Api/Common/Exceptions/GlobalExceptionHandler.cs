using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Srmp.Api.Common.Models;

namespace Srmp.Api.Common.Exceptions
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var response = exception switch
            {
                ValidationException validationException => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "Validation failed",
                    Errors = GroupErrors(validationException)
                },
                BadRequestException => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = exception.Message
                },
                BadHttpRequestException => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "The request could not be read."
                },
                ForbiddenException => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status403Forbidden,
                    Message = exception.Message
                },
                UnauthorizedException => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status401Unauthorized,
                    Message = exception.Message
                },
                NotFoundException => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = exception.Message
                },
                ConflictException => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status409Conflict,
                    Message = exception.Message
                },
                _ => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "Something went wrong. Please try again later."
                }
            };

            if (response.StatusCode == StatusCodes.Status500InternalServerError)
            {
                logger.LogError(exception, "Unhandled exception on {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
            }

            httpContext.Response.StatusCode = response.StatusCode;
            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            return true;
        }

        private static Dictionary<string, string[]> GroupErrors(ValidationException exception)
        {
            return exception.Errors
                .GroupBy(error => JsonNamingPolicy.CamelCase.ConvertName(error.PropertyName))
                .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
        }
    }
}
