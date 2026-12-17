using Srmp.Api.Entities.Base;
using Srmp.Api.Enums;

namespace Srmp.Api.Entities
{
    public class ServiceRequest : AuditableEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public RequestCategory Category { get; set; }
        public RequestPriority Priority { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.Submitted;

        public string CustomerId { get; set; } = string.Empty;
        public User Customer { get; set; } = null!;

        public string? AssignedToId { get; set; }
        public User? AssignedTo { get; set; }

        public ICollection<RequestStatusHistory> History { get; set; } = [];
    }

    public class RequestStatusHistory : BaseEntity
    {
        public string ServiceRequestId { get; set; } = string.Empty;
        public ServiceRequest ServiceRequest { get; set; } = null!;

        public RequestStatus Status { get; set; }
        public string ChangedById { get; set; } = string.Empty;
        public string ChangedByName { get; set; } = string.Empty;
        public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.UtcNow;
        public string? Note { get; set; }
    }
}
