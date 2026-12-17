using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Carter;
using Cortex.Mediator.DependencyInjection;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Srmp.Api.Attributes;
using Srmp.Api.Authorization.Handlers;
using Srmp.Api.Authorization.Providers;
using Srmp.Api.Common;
using Srmp.Api.Common.Behaviors;
using Srmp.Api.Common.Exceptions;
using Srmp.Api.Common.Models;
using Srmp.Api.Configurations;
using Srmp.Api.Data;
using Srmp.Api.Entities;

namespace Srmp.Api.Extensions
{
    public static class ServiceExtensions
    {
        extension(IServiceCollection services)
        {
            public void ConfigureSqlContext(IConfiguration configuration)
            {
                var databaseSettings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>();
                var connectionString = databaseSettings?.ConnectionString;

                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseNpgsql(connectionString);
                });
            }

            public void ConfigureIdentity(IConfiguration configuration)
            {
                services.Configure<SeedAdminSettings>(configuration.GetSection("SeedAdmin"));
                services.Configure<ClientSettings>(configuration.GetSection("ClientSettings"));
                services.Configure<DataProtectionTokenProviderOptions>(options => options.TokenLifespan = TimeSpan.FromHours(1));

                services.AddIdentityCore<User>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                    options.Password.RequiredLength = 8;
                    options.Password.RequireDigit = true;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireLowercase = true;
                })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();
            }

            public void ConfigureJwt(IConfiguration configuration)
            {
                var jwtSettingsSection = configuration.GetSection("JwtSettings");
                services.Configure<JwtSettings>(jwtSettingsSection);

                var jwtSettings = jwtSettingsSection.Get<JwtSettings>()!;
                if (Encoding.UTF8.GetByteCount(jwtSettings.Secret) < 32)
                {
                    throw new InvalidOperationException("JwtSettings:Secret must be set to at least 32 bytes.");
                }

                services.AddAuthentication(opt =>
                {
                    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(30),
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings.Issuer,
                        ValidAudience = jwtSettings.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
                    };
                });
            }

            public void ConfigureAuthorization()
            {
                services.AddHttpContextAccessor();
                services.AddAuthorization();
                services.AddSingleton<IAuthorizationPolicyProvider, CustomAuthorizationPolicyProvider>();
                services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
                services.AddSingleton<IAuthorizationHandler, RoleAuthorizationHandler>();
            }

            public void ConfigureCortexMediator(IConfiguration configuration)
            {
                services.AddCortexMediator(configuration, [typeof(Program)], options =>
                {
                    options.AddDefaultBehaviors();
                    options.AddOpenCommandPipelineBehavior(typeof(ValidationCommandBehavior<,>));
                    options.AddOpenCommandPipelineBehavior(typeof(ValidationCommandBehavior<>));
                    options.AddOpenQueryPipelineBehavior(typeof(ValidationQueryBehavior<,>));
                });
            }

            public void ConfigureServiceScanning()
            {
                services.Scan(scan => scan
                    .FromAssemblyOf<Program>()
                    .AddClasses(classes => classes.WithAttribute<ScopedServiceAttribute>())
                        .AsMatchingInterface()
                        .WithScopedLifetime()
                    .AddClasses(classes => classes.WithAttribute<TransientServiceAttribute>())
                        .AsMatchingInterface()
                        .WithTransientLifetime()
                    .AddClasses(classes => classes.WithAttribute<SingletonServiceAttribute>())
                        .AsMatchingInterface()
                        .WithSingletonLifetime());
            }

            public void ConfigureJson()
            {
                services.ConfigureHttpJsonOptions(options =>
                {
                    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });
            }

            public void ConfigureMapster()
            {
                services.AddMapster();
                var config = TypeAdapterConfig.GlobalSettings;
                config.Scan(typeof(Program).Assembly);
                services.AddSingleton(config);
            }

            public void ConfigureValidation()
            {
                services.AddValidation();
                services.AddValidatorsFromAssembly(typeof(Program).Assembly);
            }

            public void ConfigureApiVersioning()
            {
                services.AddEndpointsApiExplorer();
                services.AddApiVersioning(options =>
                {
                    options.AssumeDefaultVersionWhenUnspecified = true;
                    options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
                    options.ReportApiVersions = true;
                    options.ApiVersionReader = Asp.Versioning.ApiVersionReader.Combine(
                        new Asp.Versioning.UrlSegmentApiVersionReader(),
                        new Asp.Versioning.HeaderApiVersionReader("X-Api-Version"));
                })
                .AddApiExplorer(options =>
                {
                    options.GroupNameFormat = "'v'VVV";
                    options.SubstituteApiVersionInUrl = true;
                });
            }

            public void ConfigureCors(IConfiguration configuration)
            {
                var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
                if (allowedOrigins is null || allowedOrigins.Length == 0)
                {
                    throw new InvalidOperationException("No allowed origins specified in configuration.");
                }

                services.AddCors(options =>
                {
                    options.AddPolicy("CorsPolicy", builder =>
                    {
                        builder.WithOrigins(allowedOrigins)
                            .AllowAnyMethod()
                            .AllowAnyHeader();
                    });
                });
            }

            public void ConfigureRateLimiting(IConfiguration configuration)
            {
                var settings = configuration.GetSection("RateLimitSettings").Get<RateLimitSettings>() ?? new RateLimitSettings();

                services.AddRateLimiter(options =>
                {
                    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                        RateLimitPartition.GetFixedWindowLimiter(PartitionKey(context), _ => FixedWindow(settings.Global)));

                    options.AddPolicy(RateLimitPolicies.Auth, context =>
                        RateLimitPartition.GetFixedWindowLimiter(ClientIp(context), _ => FixedWindow(settings.Auth)));

                    options.OnRejected = async (context, cancellationToken) =>
                    {
                        var message = "Too many requests. Please try again later.";
                        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                        {
                            var seconds = (int)Math.Ceiling(retryAfter.TotalSeconds);
                            context.HttpContext.Response.Headers.RetryAfter = seconds.ToString();
                            message = $"Too many requests. Please try again in {seconds} seconds.";
                        }

                        var response = new ErrorResponse
                        {
                            StatusCode = StatusCodes.Status429TooManyRequests,
                            Success = false,
                            Message = message
                        };
                        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                        await context.HttpContext.Response.WriteAsJsonAsync(response, cancellationToken);
                    };
                });
            }

            public void ConfigureProblemDetails()
            {
                services.AddProblemDetails(options =>
                {
                    options.CustomizeProblemDetails = context =>
                    {
                        context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
                        context.ProblemDetails.Extensions.TryAdd("requestId", context.HttpContext.TraceIdentifier);
                    };
                });
            }

            public void ConfigureExceptionHandling()
            {
                services.AddExceptionHandler<GlobalExceptionHandler>();
            }

            public void ConfigureCarter()
            {
                services.AddCarter();
            }
        }

        private static string PartitionKey(HttpContext context)
        {
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return string.IsNullOrEmpty(userId) ? $"ip:{ClientIp(context)}" : $"user:{userId}";
        }

        private static string ClientIp(HttpContext context)
        {
            return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }

        private static FixedWindowRateLimiterOptions FixedWindow(RateLimitRule rule)
        {
            return new FixedWindowRateLimiterOptions
            {
                PermitLimit = rule.PermitLimit,
                Window = TimeSpan.FromSeconds(rule.WindowInSeconds),
                QueueLimit = 0
            };
        }
    }
}
