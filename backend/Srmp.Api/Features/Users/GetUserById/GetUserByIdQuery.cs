using Cortex.Mediator.Queries;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.GetUserById
{
    public record GetUserByIdQuery(string Id) : IQuery<UserDto>;
}
