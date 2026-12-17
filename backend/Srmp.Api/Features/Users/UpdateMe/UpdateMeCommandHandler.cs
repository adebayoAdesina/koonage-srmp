using Cortex.Mediator.Commands;
using Srmp.Api.Common.Interface;
using Srmp.Api.Features.Users.Repository;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.UpdateMe
{
    public class UpdateMeCommandHandler(
        IUserRepository _userRepository,
        ICurrentUserService _currentUserService
    ) : ICommandHandler<UpdateMeCommand, UserDto>
    {
        public async Task<UserDto> Handle(UpdateMeCommand request, CancellationToken cancellationToken)
        {
            return await _userRepository.UpdateNameAsync(_currentUserService.UserId!, request.FullName, cancellationToken);
        }
    }
}
