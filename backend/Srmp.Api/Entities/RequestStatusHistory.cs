using Srmp.Api.Entities.Base;
using Srmp.Api.Enums;

namespace Srmp.Api.Entities
{
    public class RequestStatusHistory : BaseEntity
    {
        public string ServiceRequestId { get; set; } = string.Empty;
        public ServiceRequest ServiceRequest { get; set; } = null!;

        public RequestStatus Status { get; set; }
        public string ChangedById { get; set; } = string.Empty;
        public User ChangedBy { get; set; } = null!;
        // copied on purpose, so history keeps the name used at the time
        public string ChangedByName { get; set; } = string.Empty;
        public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.UtcNow;
        public string? Note { get; set; }
    }
}
