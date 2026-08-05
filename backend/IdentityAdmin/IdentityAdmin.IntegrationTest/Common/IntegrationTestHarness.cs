using IdentityAdmin.Domain.Users;
using IdentityAdmin.Features.ClientApplications.Commands.CreateOpenIddictApplication;
using IdentityAdmin.Features.ClientApplications.Commands.DeleteOpenIddictApplication;
using IdentityAdmin.Features.ClientApplications.Commands.UpdateOpenIddictApplication;
using IdentityAdmin.Features.Users.Commands.AddUser;
using IdentityAdmin.Features.Users.Commands.DeleteUser;
using IdentityAdmin.Features.Users.Commands.UpdateUser;
using IdentityAdmin.Infrastructure.Contexts;
using IdentityAdmin.Infrastructure.Services.Email;
using IdentityAdmin.Infrastructure.Services.Outbox;
using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.SharedKernel.Contexts;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityAdmin.IntegrationTest.Common
{
    public sealed class IntegrationTestHarness : IAsyncDisposable
    {
        private const string DatabaseName = "project-template_integration_test";
        private const string KeepDatabaseEnvironmentVariable = "KEEP_INTEGRATION_TEST_DB";
        private static readonly Lazy<Task<IntegrationTestHarness>> SharedHarness = new(CreateSharedAsync);
        private static readonly object SyncRoot = new();
        private static bool _cleanupRegistered;
        private static bool _keepDatabase;
        private readonly ServiceProvider _provider;

        private IntegrationTestHarness(ServiceProvider provider, RecordingEmailService emailService)
        {
            _provider = provider;
            EmailService = emailService;
        }

        public IServiceProvider Services => _provider;
        public RecordingEmailService EmailService { get; }

        public static async Task<IntegrationTestHarness> CreateAsync()
        {
            var harness = await SharedHarness.Value;
            await harness.ResetAsync();
            return harness;
        }

        public async ValueTask DisposeAsync()
        {
            await Task.CompletedTask;
        }

        private async Task ResetAsync()
        {
            await using var scope = _provider.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<IdentityAdminDbContext>();
            await db.Database.EnsureDeletedAsync();
            await db.Database.EnsureCreatedAsync();

            EmailService.SentMessages.Clear();
        }

        private static async Task<IntegrationTestHarness> CreateSharedAsync()
        {
            _keepDatabase = IsEnabled(Environment.GetEnvironmentVariable(KeepDatabaseEnvironmentVariable));

            var connectionString = $"Server=localhost;Database={DatabaseName};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;";

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    [AppStrings.ConfigKeys.IdentityServerBaseUrl] = "https://identity.example.com"
                })
                .Build();

            var emailService = new RecordingEmailService();

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddSingleton(configuration);
            services.AddDbContext<IdentityAdminDbContext>(options => options.UseSqlServer(connectionString, sqlOptions =>
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorNumbersToAdd: null)));
            services.AddScoped<IIdentityAdminDbContext>(sp => sp.GetRequiredService<IdentityAdminDbContext>());
            services.AddDataProtection().SetApplicationName("IdentityAdmin.IntegrationTest");
            services.AddIdentity<ApplicationUser, ApplicationRole>()
                .AddEntityFrameworkStores<IdentityAdminDbContext>()
                .AddDefaultTokenProviders();

            services.AddScoped<IEmailOutboxService, EmailOutboxService>();
            services.AddSingleton<IEmailService>(emailService);
            services.AddScoped<IOutboxProcessor, OutboxProcessor>();
            services.AddScoped<AddUserHandler>();
            services.AddScoped<UpdateUserHandler>();
            services.AddScoped<DeleteUserHandler>();
            services.AddScoped<CreateOpenIddictApplicationHandler>();
            services.AddScoped<UpdateOpenIddictApplicationHandler>();
            services.AddScoped<DeleteOpenIddictApplicationHandler>();
            services.Configure<OutboxProcessingOptions>(options =>
            {
                options.BatchSize = 10;
                options.MaxRetryCount = 3;
                options.PollIntervalSeconds = 1;
                options.LockTimeoutMinutes = 1;
            });

            var provider = services.BuildServiceProvider();
            var harness = new IntegrationTestHarness(provider, emailService);

            if (!_cleanupRegistered)
            {
                lock (SyncRoot)
                {
                    if (!_cleanupRegistered)
                    {
                        AppDomain.CurrentDomain.ProcessExit += (_, _) => CleanupOnProcessExit(provider);
                        _cleanupRegistered = true;
                    }
                }
            }

            await harness.ResetAsync();
            return harness;
        }

        private static void CleanupOnProcessExit(ServiceProvider provider)
        {
            if (_keepDatabase)
            {
                return;
            }

            try
            {
                using var scope = provider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<IdentityAdminDbContext>();
                db.Database.EnsureDeleted();
            }
            catch
            {
                // Best-effort cleanup only.
            }
        }

        private static bool IsEnabled(string? value)
        {
            return !string.IsNullOrWhiteSpace(value)
                && (value.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                    || value.Equals("on", StringComparison.OrdinalIgnoreCase));
        }
    }

    public sealed class RecordingEmailService : IEmailService
    {
        public List<(string To, string Subject, string Body)> SentMessages { get; } = new();

        public Task SendEmailAsync(string to, string subject, string body)
        {
            SentMessages.Add((to, subject, body));
            return Task.CompletedTask;
        }
    }
}