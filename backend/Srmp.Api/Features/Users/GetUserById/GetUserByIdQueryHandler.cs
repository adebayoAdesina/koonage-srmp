using Cortex.Mediator.Queries;
using Srmp.Api.Features.Users.Repository;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.GetUserById
{
    public class GetUserByIdQueryHandler(
        IUserRepository _userRepository
    ) : IQueryHandler<GetUserByIdQuery, UserDto>
    {
        public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            return await _userRepository.GetByIdAsync(request.Id, cancellationToken);
        }
    }
}
