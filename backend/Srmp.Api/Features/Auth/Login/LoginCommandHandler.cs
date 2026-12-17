using Cortex.Mediator.Commands;
using Srmp.Api.Common.Exceptions;
using Srmp.Api.Common.Interface;
using Srmp.Api.Entities;
using Srmp.Api.Features.Auth.Repository;
using Srmp.Api.Features.Auth.Responses;

namespace Srmp.Api.Features.Auth.Login
{
    public class LoginCommandHandler(
        IAuthRepository _repository,
        ITokenService _tokenService
    ) : ICommandHandler<LoginCommand, LoginDto>
    {
        public async Task<LoginDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.FindByEmailAsync(request.Email);
            if (user is null)
            {
                // same message as a wrong password, so nobody can use this to find out which emails exist
                throw new UnauthorizedException("Invalid email or password.");
            }

            if (await _repository.IsLockedOutAsync(user))
            {
                throw new UnauthorizedException("Your account is temporarily locked. Please try again later.");
            }

            if (!await _repository.CheckPasswordAsync(user, request.Password))
            {
                await _repository.RecordFailedSignInAsync(user);
                throw new UnauthorizedException("Invalid email or password.");
            }

            await _repository.ClearFailedSignInsAsync(user);

            // a new refresh token on every login, so the old one stops working
            var refreshToken = _tokenService.IssueRefreshToken(user);
            if (!await _repository.TryUpdateAsync(user))
            {
                throw new ConflictException("Sign in could not be completed. Please try again.");
            }

            return new LoginDto
            {
                AccessToken = await _tokenService.GenerateAccessToken(user),
                RefreshToken = refreshToken,
                FullName = user.FullName,
                Email = user.Email!,
                Role = await _repository.GetRoleAsync(user)
            };
        }
    }
}
