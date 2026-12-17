using Cortex.Mediator.Commands;
using Srmp.Api.Common.Exceptions;
using Srmp.Api.Common.Interface;
using Srmp.Api.Entities;
using Srmp.Api.Features.Auth.Repository;

namespace Srmp.Api.Features.Auth.Logout
{
    public class LogoutCommandHandler(
        IAuthRepository _repository,
        ICurrentUserService _currentUserService
    ) : ICommandHandler<LogoutCommand>
    {
        public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.FindByIdAsync(_currentUserService.UserId!);
            if (user is null)
            {
                return;
            }

            // without a refresh token the session ends when the current access token expires
            user.RefreshTokenHash = null;
            user.RefreshTokenExpiresAt = null;

            if (!await _repository.TryUpdateAsync(user))
            {
                throw new ConflictException("Sign out could not be completed. Please try again.");
            }
        }
    }
}
