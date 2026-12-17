namespace Srmp.Api.Configurations
{
    public class ClientSettings
    {
        // where the web app lives, used to build links in emails
        public string BaseUrl { get; set; } = string.Empty;

        // lets anyone who knows an email set its password without proving they own it
        public bool AllowPasswordResetWithoutEmail { get; set; }
    }
}
