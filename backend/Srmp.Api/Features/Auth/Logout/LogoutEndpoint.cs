using Carter;
using Cortex.Mediator;
using Srmp.Api.Common;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;

namespace Srmp.Api.Features.Auth.Logout
{
    public class LogoutEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("auth/logout", async (IMediator mediator, CancellationToken cancellationToken) =>
            {
                await mediator.SendCommandAsync<LogoutCommand>(new LogoutCommand(), cancellationToken);

                var response = ApiResponse.Ok("Logged out successfully");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.Auth.GetDescription())
            .WithName(nameof(LogoutEndpoint))
            .WithSummary("Log out")
            .WithDescription("Deletes the refresh token. The client should also discard its access token.")
            .Produces<ApiResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();
        }
    }
}
