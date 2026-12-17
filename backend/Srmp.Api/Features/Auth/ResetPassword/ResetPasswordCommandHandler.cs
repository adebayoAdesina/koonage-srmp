using Cortex.Mediator.Commands;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using Srmp.Api.Common.Exceptions;
using Srmp.Api.Entities;
using Srmp.Api.Features.Auth.Repository;

namespace Srmp.Api.Features.Auth.ResetPassword
{
    public class ResetPasswordCommandHandler(
        IAuthRepository _repository
    ) : ICommandHandler<ResetPasswordCommand>
    {
        private const string InvalidLink = "This reset link is invalid or has expired.";

        public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.FindByEmailAsync(request.Email)
                ?? throw new BadRequestException(InvalidLink);

            if (!await _repository.TryResetPasswordAsync(user, Decode(request.Token), request.Password))
            {
                throw new BadRequestException(InvalidLink);
            }

            // whoever knew the old password must not keep a session
            user.RefreshTokenHash = null;
            user.RefreshTokenExpiresAt = null;
            user.LockoutEnd = null;
            user.AccessFailedCount = 0;
            await _repository.TryUpdateAsync(user);
        }

        private static string Decode(string token)
        {
            try
            {
                return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            }
            catch (FormatException)
            {
                throw new BadRequestException(InvalidLink);
            }
        }
    }
}
