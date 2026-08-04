using IdentityAdmin.Infrastructure.Services.Outbox;
using Microsoft.Extensions.Options;

namespace IdentityAdmin.EmailWorker
{
    public class EmailOutboxWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IOptions<OutboxProcessingOptions> _options;
        private readonly ILogger<EmailOutboxWorker> _logger;

        public EmailOutboxWorker(
            IServiceScopeFactory scopeFactory,
            IOptions<OutboxProcessingOptions> options,
            ILogger<EmailOutboxWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _options = options;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Email outbox worker started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var processor = scope.ServiceProvider.GetRequiredService<IOutboxProcessor>();
                    var processedCount = await processor.ProcessPendingAsync(stoppingToken);

                    if (processedCount > 0)
                    {
                        _logger.LogInformation("Email outbox worker processed {ProcessedCount} message(s).", processedCount);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unhandled failure while polling email outbox.");
                }

                await Task.Delay(TimeSpan.FromSeconds(_options.Value.PollIntervalSeconds), stoppingToken);
            }

            _logger.LogInformation("Email outbox worker stopped.");
        }
    }
}