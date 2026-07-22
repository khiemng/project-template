using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IdentityAdmin.Features.ClientApplications.Commands.DeleteOpenIddictApplication
{
    public class DeleteOpenIddictApplicationHandler : IRequestHandler<DeleteOpenIddictApplicationCommand, Result>
    {
        private readonly IIdentityAdminDbContext _dbContext;
        private readonly ILogger<DeleteOpenIddictApplicationHandler> _logger;

        public DeleteOpenIddictApplicationHandler(
            IIdentityAdminDbContext dbContext,
            ILogger<DeleteOpenIddictApplicationHandler> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<Result> Handle(DeleteOpenIddictApplicationCommand request, CancellationToken cancellationToken)
        {
            var application = await _dbContext.OpenIddictApplications
                .SingleOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

            if (application == null)
            {
                return Result.Fail("OpenIddict application not found.");
            }

            var clientId = application.ClientId ?? string.Empty;
            var authorizationIds = await _dbContext.OpenIddictAuthorizations
                .Where(item => EF.Property<string?>(item, "ApplicationId") == request.Id)
                .Select(item => item.Id)
                .ToListAsync(cancellationToken);

            var tokens = await _dbContext.OpenIddictTokens
                .Where(item => EF.Property<string?>(item, "ApplicationId") == request.Id ||
                    (EF.Property<string?>(item, "AuthorizationId") != null &&
                     authorizationIds.Contains(EF.Property<string>(item, "AuthorizationId"))))
                .ToListAsync(cancellationToken);

            var authorizations = await _dbContext.OpenIddictAuthorizations
                .Where(item => EF.Property<string?>(item, "ApplicationId") == request.Id)
                .ToListAsync(cancellationToken);

            var efDbContext = _dbContext as DbContext;
            var useTransaction = !string.Equals(
                efDbContext?.Database.ProviderName,
                "Microsoft.EntityFrameworkCore.InMemory",
                StringComparison.Ordinal);

            if (!useTransaction)
            {
                return await DeleteApplicationAsync(
                    request.Id,
                    clientId,
                    application,
                    tokens,
                    authorizations,
                    cancellationToken);
            }

            if (efDbContext == null)
            {
                throw new InvalidOperationException("IIdentityAdminDbContext must be backed by a DbContext to use execution strategy.");
            }

            var strategy = efDbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
                await DeleteApplicationAsync(
                    request.Id,
                    clientId,
                    application,
                    tokens,
                    authorizations,
                    cancellationToken));
        }

        private async Task<Result> DeleteApplicationAsync(
            string applicationId,
            string clientId,
            OpenIddict.EntityFrameworkCore.Models.OpenIddictEntityFrameworkCoreApplication application,
            IReadOnlyCollection<OpenIddict.EntityFrameworkCore.Models.OpenIddictEntityFrameworkCoreToken> tokens,
            IReadOnlyCollection<OpenIddict.EntityFrameworkCore.Models.OpenIddictEntityFrameworkCoreAuthorization> authorizations,
            CancellationToken cancellationToken)
        {
            var useTransaction = !string.Equals(
                (_dbContext as DbContext)?.Database.ProviderName,
                "Microsoft.EntityFrameworkCore.InMemory",
                StringComparison.Ordinal);

            try
            {
                if (useTransaction)
                {
                    await _dbContext.BeginTransactionAsync(cancellationToken);
                }

                if (tokens.Count > 0)
                {
                    _dbContext.OpenIddictTokens.RemoveRange(tokens);
                }

                if (authorizations.Count > 0)
                {
                    _dbContext.OpenIddictAuthorizations.RemoveRange(authorizations);
                }

                _dbContext.OpenIddictApplications.Remove(application);
                await _dbContext.SaveChangesAsync(cancellationToken);

                if (useTransaction)
                {
                    await _dbContext.CommitTransactionAsync(cancellationToken);
                }
            }
            catch
            {
                if (useTransaction)
                {
                    await _dbContext.RollbackTransactionAsync(cancellationToken);
                }

                throw;
            }

            _logger.LogInformation(
                "Audit OpenIddict application deleted for id {ApplicationId} and clientId {ClientId}",
                applicationId,
                clientId);

            return Result.Ok("OpenIddict application deleted.");
        }
    }
}