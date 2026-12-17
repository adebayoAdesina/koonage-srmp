using Asp.Versioning;
using Carter;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;
using Srmp.Api.Configurations;
using Srmp.Api.Data;
using Srmp.Api.Extensions;
using Srmp.Api.OpenApi;

EnvFiles.Load();

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting Srmp.Api...");
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, configuration) =>
    {
        configuration.ReadFrom.Configuration(context.Configuration);
    });

    builder.Services.ConfigureSqlContext(builder.Configuration);
    builder.Services.ConfigureIdentity(builder.Configuration);
    builder.Services.ConfigureJwt(builder.Configuration);
    builder.Services.ConfigureAuthorization();
    builder.Services.ConfigureCortexMediator(builder.Configuration);
    builder.Services.ConfigureServiceScanning();
    builder.Services.ConfigureJson();
    builder.Services.ConfigureMapster();
    builder.Services.ConfigureValidation();
    builder.Services.ConfigureApiVersioning();
    builder.Services.ConfigureCors(builder.Configuration);
    builder.Services.ConfigureRateLimiting(builder.Configuration);
    builder.Services.ConfigureProblemDetails();
    builder.Services.ConfigureExceptionHandling();
    builder.Services.ConfigureCarter();

    builder.Services.AddOpenApi(options =>
    {
        var bearer = new BearerSecuritySchemeTransformer();
        options.AddDocumentTransformer(bearer);
        options.AddOperationTransformer(bearer);
    });

    var app = builder.Build();

    app.UseStatusCodePages();
    app.UseExceptionHandler();
    app.UseHttpsRedirection();
    app.UseSerilogRequestLogging();
    app.UseCors("CorsPolicy");
    app.UseAuthentication();
    app.UseRateLimiter();
    app.UseAuthorization();

    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapGet("/", () => Results.Redirect("/scalar/v1")).ExcludeFromDescription();

    var versionSet = app.NewApiVersionSet()
        .HasApiVersion(new ApiVersion(1))
        .ReportApiVersions()
        .Build();

    app.MapGroup("api/v{version:apiVersion}")
        .WithApiVersionSet(versionSet)
        .MapCarter();

    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            await dbContext.Database.MigrateAsync();
        }
        await DbSeeder.SeedAsync(scope.ServiceProvider);
    }

    // used by the Docker Compose "migrate" service, which runs once before the API starts
    if (args.Contains("migrate"))
    {
        Log.Information("Database is up to date.");
        return;
    }

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    Environment.ExitCode = 1;
}
finally
{
    Log.CloseAndFlush();
}
