using Carter;
using Cortex.Mediator;
using Srmp.Api.Common;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;

namespace Srmp.Api.Features.Auth.ResetPassword
{
    public class ResetPasswordEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("auth/reset-password", async (ResetPasswordCommand command, IMediator mediator, CancellationToken cancellationToken) =>
            {
                await mediator.SendCommandAsync<ResetPasswordCommand>(command, cancellationToken);

                var response = ApiResponse.Ok("Password changed. You can now sign in.");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.Auth.GetDescription())
            .WithName(nameof(ResetPasswordEndpoint))
            .WithSummary("Set a new password")
            .WithDescription("Uses the token from the reset link. Ends any existing session.")
            .Produces<ApiResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status429TooManyRequests)
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicies.Auth);
        }
    }
}
