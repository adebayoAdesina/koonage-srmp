using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Srmp.Api.Common.Models;
using Srmp.Api.Features.Auth.Responses;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Tests;

[Collection(ApiCollection.Name)]
public class UserEndpointTests(ApiFactory factory)
{
    private const string Password = "Str0ng#Pass";
    private const string Users = "/api/v1/users";

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task A_customer_cannot_list_or_read_other_users()
    {
        var (token, _) = await SignInNewCustomer();
        var (_, other) = await SignInNewCustomer();

        Assert.Equal(HttpStatusCode.Forbidden, (await Send(HttpMethod.Get, Users, token)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await Send(HttpMethod.Get, $"{Users}/{other.Id}", token)).StatusCode);
    }

    [Fact]
    public async Task An_administrator_can_search_filter_and_read_users()
    {
        var (_, customer) = await SignInNewCustomer();
        var admin = await Login(ApiFactory.AdminEmail, ApiFactory.AdminPassword);

        var byEmail = await ReadPage($"{Users}?search={customer.Email.ToUpperInvariant()}", admin);
        var administrators = await ReadPage($"{Users}?role=Administrator", admin);
        var wildcard = await ReadPage($"{Users}?search=%25", admin);
        var single = await Send(HttpMethod.Get, $"{Users}/{customer.Id}", admin);
        var missing = await Send(HttpMethod.Get, $"{Users}/does-not-exist", admin);

        Assert.Equal(customer.Id, Assert.Single(byEmail).GetProperty("id").GetString());
        Assert.Equal(ApiFactory.AdminEmail, Assert.Single(administrators).GetProperty("email").GetString());
        Assert.Empty(wildcard);
        Assert.Equal(HttpStatusCode.OK, single.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Only_administrators_see_the_team_including_those_with_nothing_assigned()
    {
        var (customer, _) = await SignInNewCustomer();
        var admin = await Login(ApiFactory.AdminEmail, ApiFactory.AdminPassword);

        var refused = await Send(HttpMethod.Get, $"{Users}/team", customer);
        var team = await (await Send(HttpMethod.Get, $"{Users}/team", admin)).Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        var member = Assert.Single(team.GetProperty("data").EnumerateArray());
        Assert.Equal(ApiFactory.AdminEmail, member.GetProperty("email").GetString());
        Assert.True(member.GetProperty("open").GetInt32() >= 0);
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("per_page=101")]
    public async Task Paging_outside_the_limits_is_rejected(string query)
    {
        var admin = await Login(ApiFactory.AdminEmail, ApiFactory.AdminPassword);

        Assert.Equal(HttpStatusCode.BadRequest, (await Send(HttpMethod.Get, $"{Users}?{query}", admin)).StatusCode);
    }

    [Fact]
    public async Task A_user_can_change_their_own_name_but_not_their_role()
    {
        var (token, me) = await SignInNewCustomer();

        var response = await Send(HttpMethod.Put, $"{Users}/me", token, new { fullName = "Amara Bello", role = "Administrator" });
        var updated = (await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>())!.Data!;

        Assert.Equal("Amara Bello", updated.FullName);
        Assert.Equal("Customer", updated.Role);
        Assert.Equal(me.Id, updated.Id);
    }

    private async Task<(string Token, UserDto Me)> SignInNewCustomer()
    {
        var email = $"{Guid.NewGuid():N}@example.com";
        var registered = await _client.PostAsJsonAsync("/api/v1/auth/register",
            new { fullName = "Ada Okafor", email, password = Password, confirmPassword = Password });
        registered.EnsureSuccessStatusCode();

        var token = await Login(email, Password);
        var response = await Send(HttpMethod.Get, $"{Users}/me", token);
        var me = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        return (token, me!.Data!);
    }

    private async Task<string> Login(string email, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new { email, password });
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<LoginDto>>();
        return body!.Data!.AccessToken;
    }

    private async Task<List<JsonElement>> ReadPage(string url, string token)
    {
        var response = await Send(HttpMethod.Get, url, token);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return [.. body.GetProperty("data").GetProperty("data").EnumerateArray()];
    }

    private Task<HttpResponseMessage> Send(HttpMethod method, string url, string token, object? body = null)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return _client.SendAsync(request);
    }
}
