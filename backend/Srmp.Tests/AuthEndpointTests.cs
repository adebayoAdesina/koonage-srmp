using Srmp.Api.Configurations;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.WebUtilities;
using Srmp.Api.Common.Models;
using Srmp.Api.Features.Auth.Responses;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Tests;

[Collection(ApiCollection.Name)]
public class AuthEndpointTests(ApiFactory factory)
{
    private const string Password = "Str0ng#Pass";
    private const string Auth = "/api/v1/auth";

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Register_ignores_a_requested_role_and_creates_a_customer()
    {
        var email = NewEmail();
        var response = await _client.PostAsJsonAsync($"{Auth}/register", new
        {
            fullName = "Ada Okafor",
            email,
            password = Password,
            confirmPassword = Password,
            role = "Administrator"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var login = await Login(email, Password);
        Assert.Equal("Customer", login.Role);
    }

    [Fact]
    public async Task Register_rejects_a_duplicate_email_and_a_weak_password()
    {
        var email = await RegisterCustomer();

        var duplicate = await _client.PostAsJsonAsync($"{Auth}/register", RegisterBody(email, Password));
        var weak = await _client.PostAsJsonAsync($"{Auth}/register", RegisterBody(NewEmail(), "password"));

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, weak.StatusCode);
    }

    [Fact]
    public async Task Login_rejects_a_wrong_password_and_locks_after_repeated_failures()
    {
        var email = await RegisterCustomer();

        for (var attempt = 0; attempt < 5; attempt++)
        {
            var wrong = await _client.PostAsJsonAsync($"{Auth}/login", new { email, password = "Wrong#123" });
            Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        }

        var locked = await _client.PostAsJsonAsync($"{Auth}/login", new { email, password = Password });
        Assert.Equal(HttpStatusCode.Unauthorized, locked.StatusCode);
    }

    [Fact]
    public async Task Me_requires_a_token_and_returns_the_caller()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _client.GetAsync("/api/v1/users/me")).StatusCode);

        var admin = await Login(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var response = await Send(HttpMethod.Get, "/api/v1/users/me", admin.AccessToken);
        var me = await Read<UserDto>(response);

        Assert.Equal(ApiFactory.AdminEmail, me.Email);
        Assert.Equal("Administrator", me.Role);
    }

    [Fact]
    public async Task A_refresh_token_works_once_and_not_after_logout()
    {
        var login = await Login(await RegisterCustomer(), Password);

        var first = await Refresh(login.AccessToken, login.RefreshToken);
        var rotated = await Read<RefreshTokenDto>(first);
        var reused = await Refresh(login.AccessToken, login.RefreshToken);

        Assert.Equal(HttpStatusCode.Unauthorized, reused.StatusCode);

        Assert.Equal(HttpStatusCode.OK, (await Send(HttpMethod.Post, $"{Auth}/logout", rotated.AccessToken)).StatusCode);
        var afterLogout = await Refresh(rotated.AccessToken, rotated.RefreshToken);
        Assert.Equal(HttpStatusCode.Unauthorized, afterLogout.StatusCode);
    }

    [Fact]
    public async Task A_reset_link_changes_the_password_once_and_ends_the_session()
    {
        var email = await RegisterCustomer();
        var session = await Login(email, Password);

        await _client.PostAsJsonAsync($"{Auth}/forgot-password", new { email });
        var link = new Uri(factory.Emails.ResetLinks[email]);
        var token = QueryHelpers.ParseQuery(link.Query)["token"].ToString();
        var body = new { email, token, password = "N3w#Password", confirmPassword = "N3w#Password" };

        Assert.Equal(HttpStatusCode.OK, (await _client.PostAsJsonAsync($"{Auth}/reset-password", body)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.PostAsJsonAsync($"{Auth}/reset-password", body)).StatusCode);
        var oldSession = await Refresh(session.AccessToken, session.RefreshToken);
        Assert.Equal(HttpStatusCode.Unauthorized, oldSession.StatusCode);
        await Login(email, "N3w#Password");
    }

    [Fact]
    public async Task With_the_development_switch_a_known_email_can_reset_without_a_link()
    {
        var email = $"{Guid.NewGuid():N}@example.com";
        await _client.PostAsJsonAsync($"{Auth}/register",
            new { fullName = "Ada Okafor", email, password = "Str0ng#Pass", confirmPassword = "Str0ng#Pass" });
        var settings = factory.Services.GetRequiredService<IOptions<ClientSettings>>().Value;
        settings.AllowPasswordResetWithoutEmail = true;
        try
        {
            var unknown = await _client.PostAsJsonAsync($"{Auth}/forgot-password", new { email = "nobody@example.com" });
            var known = await _client.PostAsJsonAsync($"{Auth}/forgot-password", new { email });
            var token = (await known.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("data").GetProperty("resetToken").GetString();
            var reset = await _client.PostAsJsonAsync($"{Auth}/reset-password",
                new { email, token, password = "N3w#Password", confirmPassword = "N3w#Password" });
            var login = await _client.PostAsJsonAsync($"{Auth}/login", new { email, password = "N3w#Password" });

            Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
            Assert.Equal(HttpStatusCode.OK, reset.StatusCode);
            Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        }
        finally
        {
            settings.AllowPasswordResetWithoutEmail = false;
        }
    }

    [Fact]
    public async Task Forgot_password_answers_the_same_for_an_unknown_email()
    {
        var email = NewEmail();

        var response = await _client.PostAsJsonAsync($"{Auth}/forgot-password", new { email });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(factory.Emails.ResetLinks.ContainsKey(email));
    }

    private static string NewEmail() => $"{Guid.NewGuid():N}@example.com";

    private static object RegisterBody(string email, string password) =>
        new { fullName = "Ada Okafor", email, password, confirmPassword = password };

    private async Task<string> RegisterCustomer()
    {
        var email = NewEmail();
        var response = await _client.PostAsJsonAsync($"{Auth}/register", RegisterBody(email, Password));
        response.EnsureSuccessStatusCode();
        return email;
    }

    private async Task<LoginDto> Login(string email, string password) =>
        await Read<LoginDto>(await _client.PostAsJsonAsync($"{Auth}/login", new { email, password }));

    private Task<HttpResponseMessage> Refresh(string accessToken, string refreshToken) =>
        _client.PostAsJsonAsync($"{Auth}/refresh-token", new { accessToken, refreshToken });

    private Task<HttpResponseMessage> Send(HttpMethod method, string route, string accessToken)
    {
        var request = new HttpRequestMessage(method, route);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return _client.SendAsync(request);
    }

    private static async Task<T> Read<T>(HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<T>>();
        return body!.Data!;
    }
}
