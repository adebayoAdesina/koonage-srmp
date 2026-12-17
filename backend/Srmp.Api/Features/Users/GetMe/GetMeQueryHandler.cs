using Cortex.Mediator.Queries;
using Srmp.Api.Common.Interface;
using Srmp.Api.Features.Users.Repository;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.GetMe
{
    public class GetMeQueryHandler(
        IUserRepository _userRepository,
        ICurrentUserService _currentUserService
    ) : IQueryHandler<GetMeQuery, UserDto>
    {
        public async Task<UserDto> Handle(GetMeQuery request, CancellationToken cancellationToken)
        {
            return await _userRepository.GetByIdAsync(_currentUserService.UserId!, cancellationToken);
        }
    }
}
