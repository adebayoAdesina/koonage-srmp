using Carter;
using Cortex.Mediator;
using Srmp.Api.Common;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Auth.Responses;

namespace Srmp.Api.Features.Auth.Login
{
    public class LoginEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("auth/login", async (LoginCommand command, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var data = await mediator.SendCommandAsync<LoginCommand, LoginDto>(command, cancellationToken);

                var response = ApiResponse<LoginDto>.Ok(data, "Login successful");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.Auth.GetDescription())
            .WithName(nameof(LoginEndpoint))
            .WithSummary("Log in with email and password")
            .WithDescription("Returns an access token, to send as a Bearer token, and a refresh token. Too many wrong passwords lock the account for a while.")
            .Produces<ApiResponse<LoginDto>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status429TooManyRequests)
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicies.Auth);
        }
    }
}
