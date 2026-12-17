using Carter;
using Cortex.Mediator;
using Srmp.Api.Common;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Auth.Responses;

namespace Srmp.Api.Features.Auth.ForgotPassword
{
    public class ForgotPasswordEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("auth/forgot-password", async (ForgotPasswordCommand command, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var data = await mediator.SendCommandAsync<ForgotPasswordCommand, ForgotPasswordDto>(command, cancellationToken);

                var message = data.ResetToken is null
                    ? "If an account exists for that email, a reset link has been sent."
                    : "Choose a new password.";
                var response = ApiResponse<ForgotPasswordDto>.Ok(data, message);
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.Auth.GetDescription())
            .WithName(nameof(ForgotPasswordEndpoint))
            .WithSummary("Start a password reset")
            .WithDescription("Emails a reset link and always succeeds, so it cannot reveal which emails have accounts. With ClientSettings:AllowPasswordResetWithoutEmail (development only) it returns a reset token instead, and 404 for an unknown email.")
            .Produces<ApiResponse<ForgotPasswordDto>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status429TooManyRequests)
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicies.Auth);
        }
    }
}
