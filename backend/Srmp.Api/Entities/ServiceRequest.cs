using Srmp.Api.Common.Exceptions;
using Srmp.Api.Entities.Base;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;

namespace Srmp.Api.Entities
{
    public class ServiceRequest : AuditableEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public RequestCategory Category { get; set; }
        public RequestPriority Priority { get; set; }
        public RequestStatus Status { get; private set; } = RequestStatus.Submitted;

        public string CustomerId { get; set; } = string.Empty;
        public User Customer { get; set; } = null!;

        public string? AssignedToId { get; private set; }
        public User? AssignedTo { get; private set; }

        public ICollection<RequestStatusHistory> History { get; set; } = [];

        public static ServiceRequest Submit(string title, string description, RequestCategory category, RequestPriority priority, User customer)
        {
            var request = new ServiceRequest
            {
                Title = title.Trim(),
                Description = description.Trim(),
                Category = category,
                Priority = priority,
                CustomerId = customer.Id,
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = customer.Id
            };
            request.Record(customer, note: null);
            return request;
        }

        public void Assign(User assignee, User actor)
        {
            if (Status == RequestStatus.Resolved)
            {
                throw new ConflictException("A resolved request cannot be assigned. Reopen it first.");
            }

            AssignedToId = assignee.Id;
            AssignedTo = assignee;
            Touch(actor);

            // reassigning work that is already under way keeps its status
            if (Status == RequestStatus.Submitted)
            {
                Status = RequestStatus.Assigned;
                Record(actor, $"Assigned to {assignee.FullName}");
            }
        }

        public void ChangeStatus(RequestStatus next, User actor, string? note)
        {
            // Submitted has no entry: only Assign moves a request out of it
            var allowed = (Status, next) is
                (RequestStatus.Assigned, RequestStatus.InProgress) or
                (RequestStatus.InProgress, RequestStatus.Resolved) or
                (RequestStatus.Resolved, RequestStatus.InProgress);

            if (!allowed)
            {
                throw new ConflictException(Status == RequestStatus.Submitted
                    ? "Assign the request before changing its status."
                    : $"A request cannot move from {Status.GetDescription()} to {next.GetDescription()}.");
            }

            Status = next;
            Touch(actor);
            Record(actor, note);
        }

        private void Touch(User actor)
        {
            UpdatedAt = DateTimeOffset.UtcNow;
            UpdatedBy = actor.Id;
        }

        private void Record(User actor, string? note)
        {
            History.Add(new RequestStatusHistory
            {
                ServiceRequestId = Id,
                Status = Status,
                ChangedById = actor.Id,
                ChangedByName = actor.FullName,
                Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim()
            });
        }
    }
}
