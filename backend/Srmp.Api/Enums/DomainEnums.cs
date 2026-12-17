using System.ComponentModel;

namespace Srmp.Api.Enums
{
    public enum EndpointTag
    {
        [Description("Auth")]
        Auth,

        [Description("Service Requests")]
        ServiceRequests
    }

    public enum RequestCategory
    {
        [Description("IT Support")]
        ItSupport,
        Facilities,
        Billing,
        Access,
        General
    }

    public enum RequestPriority
    {
        Low,
        Medium,
        High,
        Urgent
    }

    public enum RequestStatus
    {
        Submitted,
        Assigned,
        [Description("In Progress")]
        InProgress,
        Resolved
    }
}
