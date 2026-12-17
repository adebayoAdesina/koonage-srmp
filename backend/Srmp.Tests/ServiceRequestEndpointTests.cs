using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Srmp.Tests;

[Collection(ApiCollection.Name)]
public class ServiceRequestEndpointTests(ApiFactory factory)
{
    private const string Password = "Str0ng#Pass";
    private const string Requests = "/api/v1/requests";

    private const string Mine = "/api/v1/requests/mine";

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task A_new_request_is_submitted_and_starts_its_history()
    {
        var customer = await NewCustomer();

        var response = await Send(HttpMethod.Post, Requests, customer, NewRequest("Printer offline"));
        var created = await Data(response);
        var history = await Data(await Send(HttpMethod.Get, $"{Requests}/{Id(created)}/history", customer));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Submitted", Text(created, "status"));
        Assert.Equal("Ada Okafor", Text(created, "customerName"));
        Assert.Equal("Submitted", Text(Assert.Single(history.EnumerateArray()), "status"));
    }

    [Fact]
    public async Task A_customer_cannot_see_another_customers_request()
    {
        var owner = await NewCustomer();
        var stranger = await NewCustomer();
        var id = await Create(owner, "Private problem");

        var read = await Send(HttpMethod.Get, $"{Requests}/{id}", stranger);
        var history = await Send(HttpMethod.Get, $"{Requests}/{id}/history", stranger);
        var list = await Data(await Send(HttpMethod.Get, Mine, stranger));
        var summary = await Data(await Send(HttpMethod.Get, "/api/v1/dashboard/summary", stranger));

        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, history.StatusCode);
        Assert.Empty(list.GetProperty("data").EnumerateArray());
        Assert.Equal(0, summary.GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Each_role_has_its_own_list()
    {
        var first = await NewCustomer();
        var second = await NewCustomer();
        var admin = await Admin();
        var marker = Guid.NewGuid().ToString("N");
        await Create(first, $"First {marker}");
        await Create(second, $"Second {marker}");

        var own = await Data(await Send(HttpMethod.Get, $"{Mine}?search={marker}", first));
        var all = await Data(await Send(HttpMethod.Get, $"{Requests}?search={marker}", admin));
        var customerOnAll = await Send(HttpMethod.Get, Requests, first);
        var adminOnMine = await Send(HttpMethod.Get, Mine, admin);

        Assert.Equal($"First {marker}", Text(Assert.Single(own.GetProperty("data").EnumerateArray()), "title"));
        Assert.Equal(2, all.GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, customerOnAll.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, adminOnMine.StatusCode);
    }

    [Fact]
    public async Task Only_administrators_assign_and_change_status_and_only_customers_submit()
    {
        var customer = await NewCustomer();
        var admin = await Admin();
        var id = await Create(customer, "Door badge");

        var assign = await Send(HttpMethod.Patch, $"{Requests}/{id}/assign", customer, new { assigneeId = "anyone" });
        var status = await Send(HttpMethod.Patch, $"{Requests}/{id}/status", customer, new { status = "Resolved" });
        var submit = await Send(HttpMethod.Post, Requests, admin, NewRequest("From an administrator"));

        Assert.Equal(HttpStatusCode.Forbidden, assign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, status.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, submit.StatusCode);
    }

    [Fact]
    public async Task A_request_moves_through_the_workflow_and_records_every_change()
    {
        var customer = await NewCustomer();
        var admin = await Admin();
        var adminId = Text(await Data(await Send(HttpMethod.Get, "/api/v1/users/me", admin)), "id");
        var id = await Create(customer, "Laptop battery");

        var assigned = await Data(await Send(HttpMethod.Patch, $"{Requests}/{id}/assign", admin, new { assigneeId = adminId }));
        await ChangeStatus(admin, id, "InProgress");
        await ChangeStatus(admin, id, "Resolved");
        var assignResolved = await Send(HttpMethod.Patch, $"{Requests}/{id}/assign", admin, new { assigneeId = adminId });
        await ChangeStatus(admin, id, "InProgress");
        var history = await Data(await Send(HttpMethod.Get, $"{Requests}/{id}/history", customer));

        Assert.Equal("Assigned", Text(assigned, "status"));
        Assert.Equal(adminId, Text(assigned, "assignedToId"));
        Assert.Equal(HttpStatusCode.Conflict, assignResolved.StatusCode);
        Assert.Equal(
            ["Submitted", "Assigned", "InProgress", "Resolved", "InProgress"],
            history.EnumerateArray().Select(entry => Text(entry, "status")));
    }

    [Fact]
    public async Task The_administrator_summary_and_filters_follow_assignment()
    {
        var customer = await NewCustomer();
        var admin = await Admin();
        var adminId = Text(await Data(await Send(HttpMethod.Get, "/api/v1/users/me", admin)), "id");
        var marker = Guid.NewGuid().ToString("N");
        var assignedId = await Create(customer, $"Assigned {marker}");
        var waitingId = await Create(customer, $"Waiting {marker}");
        (await Send(HttpMethod.Patch, $"{Requests}/{assignedId}/assign", admin, new { assigneeId = adminId })).EnsureSuccessStatusCode();

        var unassigned = await Data(await Send(HttpMethod.Get, $"{Requests}?search={marker}&unassigned=true&open=true", admin));
        var byId = await Data(await Send(HttpMethod.Get, $"{Requests}?search={waitingId}", admin));
        var summary = await Data(await Send(HttpMethod.Get, "/api/v1/dashboard/summary", admin));

        Assert.Equal(waitingId, Id(Assert.Single(unassigned.GetProperty("data").EnumerateArray())));
        Assert.Equal(waitingId, Id(Assert.Single(byId.GetProperty("data").EnumerateArray())));
        Assert.Contains(summary.GetProperty("workload").EnumerateArray(),
            row => Text(row, "assigneeId") == adminId && row.GetProperty("open").GetInt32() >= 1);
    }

    [Fact]
    public async Task Skipping_a_step_or_assigning_to_a_customer_is_refused()
    {
        var customer = await NewCustomer();
        var customerId = Text(await Data(await Send(HttpMethod.Get, "/api/v1/users/me", customer)), "id");
        var admin = await Admin();
        var id = await Create(customer, "Invoice query");

        var skipped = await Send(HttpMethod.Patch, $"{Requests}/{id}/status", admin, new { status = "Resolved" });
        var toCustomer = await Send(HttpMethod.Patch, $"{Requests}/{id}/assign", admin, new { assigneeId = customerId });

        Assert.Equal(HttpStatusCode.Conflict, skipped.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, toCustomer.StatusCode);
    }

    [Fact]
    public async Task A_request_without_a_category_or_priority_is_rejected()
    {
        var customer = await NewCustomer();

        var response = await Send(HttpMethod.Post, Requests, customer, new { title = "Help", description = "Something broke" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task The_list_searches_filters_and_the_summary_counts()
    {
        var customer = await NewCustomer();
        await Create(customer, "Wifi drops");
        await Create(customer, "Broken chair", "Facilities");

        var bySearch = await Data(await Send(HttpMethod.Get, $"{Mine}?search=WIFI", customer));
        var byCategory = await Data(await Send(HttpMethod.Get, $"{Mine}?category=Facilities&status=Submitted", customer));
        var badStatus = await Send(HttpMethod.Get, $"{Mine}?status=42", customer);
        var summary = await Data(await Send(HttpMethod.Get, "/api/v1/dashboard/summary", customer));

        Assert.Equal("Wifi drops", Text(Assert.Single(bySearch.GetProperty("data").EnumerateArray()), "title"));
        Assert.Equal("Broken chair", Text(Assert.Single(byCategory.GetProperty("data").EnumerateArray()), "title"));
        Assert.Equal(HttpStatusCode.BadRequest, badStatus.StatusCode);
        Assert.Equal(2, summary.GetProperty("total").GetInt32());
        Assert.Equal(2, summary.GetProperty("pending").GetInt32());
        Assert.Equal(0, summary.GetProperty("resolved").GetInt32());
        Assert.Equal(2, summary.GetProperty("submitted").GetInt32());
        Assert.Equal(2, summary.GetProperty("unassigned").GetInt32());
        Assert.Empty(summary.GetProperty("workload").EnumerateArray());
        Assert.Equal(2, summary.GetProperty("recentActivity").GetArrayLength());
    }

    private static object NewRequest(string title, string category = "ItSupport")
        => new { title, description = "Details of the problem", category, priority = "High" };

    private async Task<string> Create(string token, string title, string category = "ItSupport")
    {
        var response = await Send(HttpMethod.Post, Requests, token, NewRequest(title, category));
        response.EnsureSuccessStatusCode();
        return Id(await Data(response));
    }

    private async Task ChangeStatus(string token, string id, string status)
    {
        var response = await Send(HttpMethod.Patch, $"{Requests}/{id}/status", token, new { status });
        response.EnsureSuccessStatusCode();
    }

    private async Task<string> NewCustomer()
    {
        var email = $"{Guid.NewGuid():N}@example.com";
        var registered = await _client.PostAsJsonAsync("/api/v1/auth/register",
            new { fullName = "Ada Okafor", email, password = Password, confirmPassword = Password });
        registered.EnsureSuccessStatusCode();

        return await Login(email, Password);
    }

    private Task<string> Admin() => Login(ApiFactory.AdminEmail, ApiFactory.AdminPassword);

    private async Task<string> Login(string email, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new { email, password });
        return Text(await Data(response), "accessToken");
    }

    private static async Task<JsonElement> Data(HttpResponseMessage response)
        => (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("data");

    private static string Id(JsonElement element) => Text(element, "id");

    private static string Text(JsonElement element, string property) => element.GetProperty(property).GetString()!;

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
