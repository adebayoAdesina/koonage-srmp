using System.Collections.Concurrent;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Srmp.Api.Common.Interface;
using Testcontainers.PostgreSql;

namespace Srmp.Tests;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string AdminEmail = "admin@koonage.local";
    public const string AdminPassword = "Password123!";

    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public FakeEmailService Emails { get; } = new();

    public Task InitializeAsync() => _database.StartAsync();

    async Task IAsyncLifetime.DisposeAsync()
    {
        await DisposeAsync();
        await _database.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("DatabaseSettings:ConnectionString", _database.GetConnectionString());
        builder.UseSetting("JwtSettings:Secret", "test-only-signing-key-that-is-long-enough");
        builder.UseSetting("SeedAdmin:Email", AdminEmail);
        builder.UseSetting("SeedAdmin:Password", AdminPassword);
        builder.UseSetting("ClientSettings:AllowPasswordResetWithoutEmail", "false");
        builder.UseSetting("RateLimitSettings:Auth:PermitLimit", "1000");
        builder.UseSetting("RateLimitSettings:Global:PermitLimit", "1000");
        builder.ConfigureTestServices(services => services.AddSingleton<IEmailService>(Emails));
    }
}

public class FakeEmailService : IEmailService
{
    public ConcurrentDictionary<string, string> ResetLinks { get; } = new();

    public Task SendPasswordResetAsync(string email, string resetLink, CancellationToken cancellationToken)
    {
        ResetLinks[email] = resetLink;
        return Task.CompletedTask;
    }
}

// one app and database for all test classes: Serilog's startup logger cannot be frozen twice in a process
[CollectionDefinition(Name)]
public class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "api";
}
