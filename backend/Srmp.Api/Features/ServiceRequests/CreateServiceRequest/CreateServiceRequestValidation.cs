using FluentValidation;

namespace Srmp.Api.Features.ServiceRequests.CreateServiceRequest
{
    public class CreateServiceRequestCommandValidator : AbstractValidator<CreateServiceRequestCommand>
    {
        public CreateServiceRequestCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(120).WithMessage("Title must be 120 characters or fewer.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(4000).WithMessage("Description must be 4000 characters or fewer.");

            RuleFor(x => x.Category)
                .NotNull().WithMessage("Category is required.")
                .IsInEnum().WithMessage("Category is not recognised.");

            RuleFor(x => x.Priority)
                .NotNull().WithMessage("Priority is required.")
                .IsInEnum().WithMessage("Priority is not recognised.");
        }
    }
}
