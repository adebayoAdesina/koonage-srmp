using Cortex.Mediator.Queries;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.GetTeam
{
    public record GetTeamQuery : IQuery<List<TeamMemberDto>>;
}
