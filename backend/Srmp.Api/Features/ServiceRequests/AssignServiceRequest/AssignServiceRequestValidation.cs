using FluentValidation;

namespace Srmp.Api.Features.ServiceRequests.AssignServiceRequest
{
    public class AssignServiceRequestCommandValidator : AbstractValidator<AssignServiceRequestCommand>
    {
        public AssignServiceRequestCommandValidator()
        {
            RuleFor(x => x.AssigneeId).NotEmpty().WithMessage("Choose who to assign the request to.");
        }
    }
}
