using System.ComponentModel;

namespace Srmp.Api.Enums
{
    public enum EndpointTag
    {
        [Description("Authentication")]
        Auth,

        [Description("Users")]
        Users,

        [Description("Service Requests")]
        ServiceRequests,

        [Description("Dashboard")]
        Dashboard
    }
}
