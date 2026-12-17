using Carter;
using Cortex.Mediator;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.GetUserById
{
    public class GetUserByIdEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("users/{id}", async (string id, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var data = await mediator.SendQueryAsync<GetUserByIdQuery, UserDto>(new GetUserByIdQuery(id), cancellationToken);

                var response = ApiResponse<UserDto>.Ok(data, "User retrieved successfully");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.Users.GetDescription())
            .WithName(nameof(GetUserByIdEndpoint))
            .WithSummary("Get a user by id (administrators)")
            .WithDescription("Returns one account. 404 if no user has that id.")
            .Produces<ApiResponse<UserDto>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .HasPermissions(AppPermissions.UserView);
        }
    }
}
