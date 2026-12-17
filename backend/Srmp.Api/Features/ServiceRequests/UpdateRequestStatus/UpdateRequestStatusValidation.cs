using FluentValidation;

namespace Srmp.Api.Features.ServiceRequests.UpdateRequestStatus
{
    public class UpdateRequestStatusCommandValidator : AbstractValidator<UpdateRequestStatusCommand>
    {
        public UpdateRequestStatusCommandValidator()
        {
            RuleFor(x => x.Status)
                .NotNull().WithMessage("Status is required.")
                .IsInEnum().WithMessage("Status is not recognised.");

            RuleFor(x => x.Note).MaximumLength(500).WithMessage("Note must be 500 characters or fewer.");
        }
    }
}
