using IdentityAdmin.API;
using IdentityAdmin.API.Data.Seed.DataSeed;
using IdentityAdmin.API.Models;
using IdentityAdmin.Domain.Users;
using IdentityAdmin.Features.Extensions;
using IdentityAdmin.Infrastructure.Contexts;
using IdentityAdmin.Infrastructure.Extensions;
using IdentityAdmin.SharedKernel.Contexts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

var configuredLogFolder = builder.Configuration["Logging:LogFolder:Path"];
var defaultSegments = builder.Configuration.GetSection("Logging:DefaultLogFolderSegments").Get<string[]>()
 ?? new[] { "Logs", "IdentityAdmin.API" };

var pathParts = new List<string> { AppContext.BaseDirectory };
pathParts.AddRange(defaultSegments);

var resolvedLogFolder = string.IsNullOrWhiteSpace(configuredLogFolder)
 ? Path.Combine(pathParts.ToArray())
 : configuredLogFolder;

var fallbackLogFolder = Path.Combine(AppContext.BaseDirectory, "Logs", "IdentityAdmin.API");

try
{
    Directory.CreateDirectory(resolvedLogFolder);
}
catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException)
{
    // Keep app/EF tooling alive when configured folder is not writable (CI, container, restricted host)
    resolvedLogFolder = fallbackLogFolder;
    Directory.CreateDirectory(resolvedLogFolder);
}

var logFileName = builder.Configuration["Logging:LogFileName"] ?? "identityadmin_api-log-.txt";
// Ensure Serilog configuration is present and valid for hosting/tooling scenarios (dotnet-ef)
var serilogSection = builder.Configuration.GetSection("Serilog");
if (!serilogSection.Exists())
{
    // Provide a minimal Console sink configuration so Serilog.Settings.Configuration has valid values
    builder.Configuration["Serilog:Using:0"] = "Serilog.Sinks.Console";
    builder.Configuration["Serilog:MinimumLevel:Default"] = "Information";
    builder.Configuration["Serilog:WriteTo:0:Name"] = "Console";
    builder.Configuration["Serilog:WriteTo:0:Args:outputTemplate"] = "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}";
}
else
{
    // If a File sink is being used in configuration, set its path. Avoid creating Args:path without a Name element.
    var writeTo0Name = builder.Configuration["Serilog:WriteTo:0:Name"];
    if (string.IsNullOrWhiteSpace(writeTo0Name))
    {
        // If args.path exists but Name is missing, assume File sink to preserve previous intent
        if (!string.IsNullOrWhiteSpace(builder.Configuration["Serilog:WriteTo:0:Args:path"]))
        {
            builder.Configuration["Serilog:WriteTo:0:Name"] = "File";
            writeTo0Name = "File";
        }
    }

    if (string.Equals(writeTo0Name, "File", StringComparison.OrdinalIgnoreCase))
    {
        builder.Configuration["Serilog:WriteTo:0:Args:path"] = Path.Combine(resolvedLogFolder, logFileName);
    }
}

Log.Logger = new LoggerConfiguration()
 .ReadFrom.Configuration(builder.Configuration)
 .Enrich.FromLogContext()
 .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();

builder.Services.AddDataProtection();

builder.Services.AddSwaggerDocumentation();

builder.Services.AddOpenApi();

builder.Services.AddIdentityAdminFeature();

builder.Services.AddIdentityAdminInfrastructure(builder.Configuration);

builder.Services.AddMediatR(cfg =>
 cfg.RegisterServicesFromAssemblyContaining<Program>());

builder.Services
 .AddIdentity<ApplicationUser, ApplicationRole>(options =>
 {
     options.User.RequireUniqueEmail = true;
 })
 .AddSignInManager()
 .AddEntityFrameworkStores<IdentityAdminDbContext>()
 .AddDefaultTokenProviders();

// Read JWT / IdentityServer and client app settings from configuration
var jwtSection = builder.Configuration.GetSection("JwtBearer");
var authority = jwtSection["Authority"] ?? builder.Configuration["IdentityServer:BaseUrl"];
var audience = jwtSection["Audience"] ?? "user-management-api";
var requireHttpsMetadata = bool.TryParse(jwtSection["RequireHttpsMetadata"], out var requireHttps) ? requireHttps : false;
var validIssuer = jwtSection["ValidIssuer"] ?? (authority != null ? authority.TrimEnd('/') + "/" : null);

// CORS origins from configuration
var clientOrigins = builder.Configuration.GetSection("ClientApp:AllowedOrigins").Get<string[]>() ?? new[] { "http://localhost:4200" };

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.BackchannelHttpHandler = new HttpClientHandler
    {
        Proxy = null,
        UseProxy = false,
    };

    if (!string.IsNullOrEmpty(authority))
        options.Authority = authority;

    options.Audience = audience;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = validIssuer,
        ValidateAudience = true,
        ValidAudience = audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(30)
    };

    options.RequireHttpsMetadata = requireHttpsMetadata;

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = ctx =>
        {
            var tokenHeader = ctx.Request.Headers["Authorization"].ToString();
            if (!string.IsNullOrEmpty(tokenHeader) && tokenHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                var token = tokenHeader["Bearer ".Length..];
                Console.WriteLine("Raw access token received: " + token);
            }
            return Task.CompletedTask;
        },
        OnTokenValidated = ctx =>
        {
            var claims = ctx.Principal?.Claims;
            if (claims != null)
            {
                Console.WriteLine("Token validated successfully. Claims:");
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }
            return Task.CompletedTask;
        },
        OnAuthenticationFailed = ctx =>
        {
            Console.WriteLine("Token validation failed: " + ctx.Exception);
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(clientOrigins)
     .AllowAnyHeader()
     .AllowAnyMethod();
    });
});

builder.Services.Configure<IdentityServerOptions>(
 builder.Configuration.GetSection("IdentityServer"));

var app = builder.Build();

// Configure the HTTP request pipeline.
var enableSwagger = builder.Configuration.GetValue<bool>("EnableSwagger", false) || app.Environment.IsDevelopment();

if (enableSwagger)
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        // optional: set default route prefix or UI settings
        options.RoutePrefix = "swagger";
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "IdentityAdmin API v1");
    });
}

// Redirect root (/) to Swagger UI when Swagger is enabled.
// Place this BEFORE UseStaticFiles to ensure it takes precedence.
if (enableSwagger)
{
    app.Use(async (context, next) =>
    {
        if (context.Request.Path == "/" || string.Equals(context.Request.Path, string.Empty, StringComparison.Ordinal))
        {
            context.Response.Redirect("/swagger/index.html", permanent: false);
            return;
        }

        await next();
    });
}

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

var applyMigrations = app.Configuration.GetValue("ApplyMigrations", false);
var applySeedData = app.Configuration.GetValue("ApplySeedData", false);

if (applyMigrations || applySeedData)
{
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        var identityContext = scope.ServiceProvider.GetRequiredService<IIdentityAdminDbContext>();

        if (identityContext is DbContext db && applyMigrations)
        {
            logger.LogInformation("Applying EF Core migrations...");
            await db.Database.MigrateAsync();
        }

        if (applySeedData)
        {
            await DataSeeder.SeedAsync(scope.ServiceProvider, app.Configuration, logger);
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Startup initialization failed.");
    }
}

app.Run();

public partial class Program;