using System.ComponentModel;

namespace Srmp.Api.Authorization.Enums
{
    public enum AppRole
    {
        Customer,
        Administrator
    }

    public enum AppPermissions
    {
        [Description("requests.create")]
        RequestCreate,

        [Description("requests.view_own")]
        RequestViewOwn,

        [Description("requests.view_all")]
        RequestViewAll,

        [Description("requests.assign")]
        RequestAssign,

        [Description("requests.update_status")]
        RequestUpdateStatus,

        [Description("users.view")]
        UserView
    }
}
