using FluentValidation;
using Srmp.Api.Extensions;

namespace Srmp.Api.Features.Users.UpdateMe
{
    public class UpdateMeCommandValidator : AbstractValidator<UpdateMeCommand>
    {
        public UpdateMeCommandValidator()
        {
            RuleFor(x => x.FullName).MustBeValidFullName();
        }
    }
}
