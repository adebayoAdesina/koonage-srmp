using System.ComponentModel;

namespace Srmp.Api.Enums
{
    public enum RequestStatus
    {
        Submitted,
        Assigned,
        [Description("In Progress")]
        InProgress,
        Resolved
    }
}
