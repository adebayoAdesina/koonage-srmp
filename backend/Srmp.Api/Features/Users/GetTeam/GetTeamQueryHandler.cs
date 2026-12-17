using Cortex.Mediator.Queries;
using Srmp.Api.Features.Users.Repository;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.GetTeam
{
    public class GetTeamQueryHandler(
        IUserRepository _userRepository
    ) : IQueryHandler<GetTeamQuery, List<TeamMemberDto>>
    {
        public async Task<List<TeamMemberDto>> Handle(GetTeamQuery request, CancellationToken cancellationToken)
        {
            return await _userRepository.GetTeamAsync(cancellationToken);
        }
    }
}
