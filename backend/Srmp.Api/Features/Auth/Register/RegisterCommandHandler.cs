using Cortex.Mediator.Commands;
using Srmp.Api.Entities;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Auth.Repository;
using Srmp.Api.Features.Auth.Responses;

namespace Srmp.Api.Features.Auth.Register
{
    public class RegisterCommandHandler(
        IAuthRepository _repository
    ) : ICommandHandler<RegisterCommand, RegisterDto>
    {
        public async Task<RegisterDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var (firstName, lastName) = request.FullName.SplitFullName();
            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                UserName = request.Email,
                Email = request.Email
            };

            // always Customer: the role is never taken from the request
            await _repository.CreateCustomerAsync(user, request.Password, cancellationToken);

            return new RegisterDto { FullName = user.FullName, Email = user.Email };
        }
    }
}
