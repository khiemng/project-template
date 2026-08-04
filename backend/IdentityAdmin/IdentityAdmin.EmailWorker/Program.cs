using IdentityAdmin.EmailWorker;
using IdentityAdmin.Infrastructure.Extensions;
using IdentityAdmin.Infrastructure.Services.Outbox;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddIdentityAdminInfrastructure(builder.Configuration);
builder.Services.AddHostedService<EmailOutboxWorker>();

await builder.Build().RunAsync();