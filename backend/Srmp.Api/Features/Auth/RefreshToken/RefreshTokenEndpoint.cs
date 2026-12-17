using Carter;
using Cortex.Mediator;
using Srmp.Api.Common;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Auth.Responses;

namespace Srmp.Api.Features.Auth.RefreshToken
{
    public class RefreshTokenEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("auth/refresh-token", async (RefreshTokenCommand command, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var data = await mediator.SendCommandAsync<RefreshTokenCommand, RefreshTokenDto>(command, cancellationToken);

                var response = ApiResponse<RefreshTokenDto>.Ok(data, "Token refreshed successfully");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.Auth.GetDescription())
            .WithName(nameof(RefreshTokenEndpoint))
            .WithSummary("Get a new access token")
            .WithDescription("Send the expired access token with the refresh token to receive a new pair. The refresh token sent stops working.")
            .Produces<ApiResponse<RefreshTokenDto>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status429TooManyRequests)
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicies.Auth);
        }
    }
}
