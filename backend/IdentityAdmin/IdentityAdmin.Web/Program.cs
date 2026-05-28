using IdentityAdmin.Domain.Users;
using IdentityAdmin.Features.Extensions;
using IdentityAdmin.Infrastructure.Contexts;
using IdentityAdmin.Infrastructure.Extensions;
using IdentityAdmin.Web.Data;
using IdentityAdmin.Web.Extensions;
using IdentityAdmin.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using Serilog.Events;
using Microsoft.AspNetCore.DataProtection;
using System.Threading.RateLimiting;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Logging folder configuration
        var configuredLogFolder = builder.Configuration["Logging:LogFolder:Path"];
        var defaultSegments = builder.Configuration.GetSection("Logging:DefaultLogFolderSegments").Get<string[]>()
                              ?? new[] { "Logs", "IdentityAdmin.Web" };

        var pathParts = new List<string> { AppContext.BaseDirectory };
        pathParts.AddRange(defaultSegments);

        var logFolder = string.IsNullOrWhiteSpace(configuredLogFolder)
            ? Path.Combine(pathParts.ToArray())
            : configuredLogFolder;

        Directory.CreateDirectory(logFolder);

        var logFileName = builder.Configuration["Logging:LogFileName"] ?? "identityadmin_web-log-.txt";

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.File(
                path: Path.Combine(logFolder, logFileName),
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 31,
                rollOnFileSizeLimit: true)
            .CreateLogger();

        builder.Host.UseSerilog();

        try
        {
            Log.Information("Starting IdentityAdmin.Web host");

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

            // DataProtection MUST be registered before builder.Build()
            var home = Environment.GetEnvironmentVariable("HOME");
            var keyPath = string.IsNullOrWhiteSpace(home)
                ? Path.Combine(builder.Environment.ContentRootPath, "DataProtection-Keys")
                : Path.Combine(home, "ASP.NET", "DataProtection-Keys");

            Directory.CreateDirectory(keyPath);

            builder.Services.AddDataProtection()
                .PersistKeysToFileSystem(new DirectoryInfo(keyPath))
                .SetApplicationName("IdentityAdmin.Web");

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
            // .AddNegotiate() removed � not supported on Linux (Azure App Service)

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

            //builder.Services.AddHostedService<TestDataWorker>();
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
}