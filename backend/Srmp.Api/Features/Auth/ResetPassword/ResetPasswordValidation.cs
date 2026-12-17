using FluentValidation;
using Srmp.Api.Extensions;

namespace Srmp.Api.Features.Auth.ResetPassword
{
    public class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Email is not valid.")
                .MaximumLength(256).WithMessage("Email cannot be longer than 256 characters.");

            RuleFor(x => x.Token).NotEmpty().WithMessage("Reset token is required.");

            RuleFor(x => x.Password).MustBeValidPassword();

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Please confirm your password.")
                .Equal(x => x.Password).WithMessage("Passwords do not match.");
        }
    }
}
