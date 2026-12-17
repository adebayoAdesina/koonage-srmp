using Carter;
using Cortex.Mediator;
using Srmp.Api.Common;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;

namespace Srmp.Api.Features.Auth.ForgotPassword
{
    public class ForgotPasswordEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("auth/forgot-password", async (ForgotPasswordCommand command, IMediator mediator, CancellationToken cancellationToken) =>
            {
                await mediator.SendCommandAsync<ForgotPasswordCommand>(command, cancellationToken);

                var response = ApiResponse.Ok("If an account exists for that email, a reset link has been sent.");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.Auth.GetDescription())
            .WithName(nameof(ForgotPasswordEndpoint))
            .WithSummary("Request a password reset link")
            .WithDescription("Always succeeds, so it cannot be used to find out which emails have accounts.")
            .Produces<ApiResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status429TooManyRequests)
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicies.Auth);
        }
    }
}
