using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.Repository
{
    public interface IUserRepository
    {
        Task<UserDto> GetByIdAsync(string id, CancellationToken cancellationToken = default);
        Task<PagedList<UserDto>> GetAllAsync(UserFilter filter, int page, int pageSize, CancellationToken cancellationToken = default);
        Task<List<TeamMemberDto>> GetTeamAsync(CancellationToken cancellationToken = default);
        Task<UserDto> UpdateNameAsync(string id, string fullName, CancellationToken cancellationToken = default);
    }
}
