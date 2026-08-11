using IdentityAdmin.Domain.Users;
using IdentityAdmin.Features.Extensions;
using IdentityAdmin.Infrastructure.Contexts;
using IdentityAdmin.Infrastructure.Extensions;
using IdentityAdmin.Web.Extensions;
using IdentityAdmin.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using Serilog.Events;
using System.Threading.RateLimiting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var (logFilePath, fallbackUsed) = ResolveLogFilePath(builder.Configuration, builder.Environment.ContentRootPath);

        var defaultLevel = ParseLogLevel(builder.Configuration["Logging:LogLevel:Default"], LogEventLevel.Information);
        var microsoftLevel = ParseLogLevel(builder.Configuration["Logging:LogLevel:Microsoft"], LogEventLevel.Warning);
        var aspnetLevel = ParseLogLevel(builder.Configuration["Logging:LogLevel:Microsoft.AspNetCore"], LogEventLevel.Warning);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Is(defaultLevel)
            .MinimumLevel.Override("Microsoft", microsoftLevel)
            .MinimumLevel.Override("Microsoft.AspNetCore", aspnetLevel)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File(
                path: logFilePath,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 31,
                rollOnFileSizeLimit: true,
                shared: true)
            .CreateLogger();

        builder.Host.UseSerilog();

        try
        {
            if (fallbackUsed)
            {
                Log.Warning("Configured log folder was not writable. Using fallback folder for file sink.");
            }

            builder.Services.AddControllersWithViews();
            builder.Services.AddIdentityAdminFeature();
            builder.Services.AddIdentityAdminInfrastructure(builder.Configuration);

            builder.Services
                .AddIdentityCore<ApplicationUser>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                })
                .AddSignInManager()
                .AddEntityFrameworkStores<IdentityAdminDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                var loginPath = "/Auth/Login";
                options.LoginPath = loginPath;
                options.ReturnUrlParameter = "returnUrl";
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
            if (corsOrigins.Length == 0)
            {
                Log.Warning("No CORS origins configured (Cors:AllowedOrigins). If you are running in Local, add http://localhost:4200 to appsettings.Local.json.");
            }

            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.WithOrigins(corsOrigins)
                          .SetIsOriginAllowedToAllowWildcardSubdomains()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            builder.Services.AddConfiguredOpenIddict(builder.Configuration, builder.Environment);
            builder.Services.AddScoped<IPostLogoutRedirectUriService, PostLogoutRedirectUriService>();

            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("login", opt =>
                {
                    opt.PermitLimit = 10;
                    opt.Window = TimeSpan.FromMinutes(1);
                    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    opt.QueueLimit = 0;
                });
                options.AddFixedWindowLimiter("password-reset", opt =>
                {
                    opt.PermitLimit = 5;
                    opt.Window = TimeSpan.FromMinutes(1);
                    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    opt.QueueLimit = 0;
                });
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            });

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            builder.Services.AddAntiforgery(options =>
            {
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            builder.Services.AddOpenTelemetry()
                .ConfigureResource(resource => resource
                    .AddService("identityadmin-web"))
                .WithTracing(tracing => tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter())
                .WithMetrics(metrics => metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter());

            var app = builder.Build();

            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            });

            app.UseCertificateForwarding();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.Use(async (context, next) =>
            {
                await next();
            });

            app.UseSerilogRequestLogging();
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCors();
            app.UseRouting();
            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Host terminated unexpectedly");
            throw;
        }
        finally
        {
            Log.Information("Shutting down IdentityAdmin.Web host");
            Log.CloseAndFlush();
        }
    }

    private static LogEventLevel ParseLogLevel(string? value, LogEventLevel fallback)
    {
        return Enum.TryParse<LogEventLevel>(value, true, out var level) ? level : fallback;
    }


    private static (string LogFilePath, bool FallbackUsed) ResolveLogFilePath(IConfiguration configuration, string contentRootPath)
    {
        var configuredLogFolder = configuration["Logging:LogFolder:Path"];
        var defaultSegments = configuration.GetSection("Logging:DefaultLogFolderSegments").Get<string[]>()
                              ?? new[] { "Logs", "IdentityAdmin.Web" };
        var logFileName = configuration["Logging:LogFileName"] ?? "identityadmin_web-log-.txt";

        var defaultLocalFolder = Path.Combine(new[] { contentRootPath }.Concat(defaultSegments).ToArray());
        var defaultAzureLinuxFolder = "/home/LogFiles/identityadmin.web";
        var fallbackFolder = defaultLocalFolder;

        var resolvedLogFolder = string.IsNullOrWhiteSpace(configuredLogFolder)
            ? (OperatingSystem.IsLinux() ? defaultAzureLinuxFolder : defaultLocalFolder)
            : configuredLogFolder;

        try
        {
            Directory.CreateDirectory(resolvedLogFolder);
            return (Path.Combine(resolvedLogFolder, logFileName), false);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException)
        {
            Directory.CreateDirectory(fallbackFolder);
            return (Path.Combine(fallbackFolder, logFileName), true);
        }
    }
}