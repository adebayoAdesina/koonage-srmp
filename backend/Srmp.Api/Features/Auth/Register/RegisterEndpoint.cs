using Carter;
using Cortex.Mediator;
using Srmp.Api.Common;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Auth.Responses;

namespace Srmp.Api.Features.Auth.Register
{
    public class RegisterEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("auth/register", async (RegisterCommand command, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var data = await mediator.SendCommandAsync<RegisterCommand, RegisterDto>(command, cancellationToken);

                var response = ApiResponse<RegisterDto>.Ok(data, "Registration successful", StatusCodes.Status201Created);
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.Auth.GetDescription())
            .WithName(nameof(RegisterEndpoint))
            .WithSummary("Register a customer")
            .WithDescription("Creates a Customer account. Administrators cannot be created through the API. Passwords need at least 8 characters with an uppercase letter, a lowercase letter, a number and a special character.")
            .Produces<ApiResponse<RegisterDto>>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status429TooManyRequests)
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicies.Auth);
        }
    }
}
