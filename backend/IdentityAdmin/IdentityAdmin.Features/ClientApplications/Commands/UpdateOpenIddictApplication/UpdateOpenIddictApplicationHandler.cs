using IdentityAdmin.Features.ClientApplications.Support;
using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IdentityAdmin.Features.ClientApplications.Commands.UpdateOpenIddictApplication
{
    public class UpdateOpenIddictApplicationHandler : IRequestHandler<UpdateOpenIddictApplicationCommand, Result>
    {
        private readonly IIdentityAdminDbContext _dbContext;
        private readonly ILogger<UpdateOpenIddictApplicationHandler> _logger;

        public UpdateOpenIddictApplicationHandler(
            IIdentityAdminDbContext dbContext,
            ILogger<UpdateOpenIddictApplicationHandler> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<Result> Handle(UpdateOpenIddictApplicationCommand request, CancellationToken cancellationToken)
        {
            var application = await _dbContext.OpenIddictApplications
                .SingleOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

            if (application == null)
            {
                return Result.Fail("OpenIddict application not found.");
            }

            var clientIdExists = await _dbContext.OpenIddictApplications
                .AnyAsync(item => item.Id != request.Id && item.ClientId == request.ClientId, cancellationToken);

            if (clientIdExists)
            {
                return Result.Fail("Client id already exists.");
            }

            OpenIddictApplicationSerialization.ApplyManagedFields(
                application,
                request.ClientId,
                request.DisplayName,
                application.ClientType ?? OpenIddictApplicationConstants.ConfidentialClientType,
                request.ConsentType,
                request.RedirectUris,
                request.PostLogoutRedirectUris,
                request.Permissions,
                request.RequirePkce);

            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Audit OpenIddict application updated for id {ApplicationId} and clientId {ClientId}",
                request.Id,
                request.ClientId);

            return Result.Ok("OpenIddict application updated.");
        }
    }
}