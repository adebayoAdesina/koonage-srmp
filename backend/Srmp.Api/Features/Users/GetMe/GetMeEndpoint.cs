using Carter;
using Cortex.Mediator;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.GetMe
{
    public class GetMeEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("users/me", async (IMediator mediator, CancellationToken cancellationToken) =>
            {
                var data = await mediator.SendQueryAsync<GetMeQuery, UserDto>(new GetMeQuery(), cancellationToken);

                var response = ApiResponse<UserDto>.Ok(data, "User retrieved successfully");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.Users.GetDescription())
            .WithName(nameof(GetMeEndpoint))
            .WithSummary("Get the signed-in user")
            .WithDescription("Returns the caller id, name, email and role.")
            .Produces<ApiResponse<UserDto>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();
        }
    }
}
