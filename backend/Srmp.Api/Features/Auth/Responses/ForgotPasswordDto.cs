namespace Srmp.Api.Features.Auth.Responses
{
    // ResetToken is only filled when resetting without email is switched on
    public record ForgotPasswordDto(string? ResetToken);
}
