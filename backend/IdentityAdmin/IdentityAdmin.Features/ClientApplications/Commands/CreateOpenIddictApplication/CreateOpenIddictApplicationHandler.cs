using System.Security.Cryptography;
using IdentityAdmin.Features.ClientApplications.Contracts;
using IdentityAdmin.Features.ClientApplications.Support;
using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IdentityAdmin.Features.ClientApplications.Commands.CreateOpenIddictApplication
{
    public class CreateOpenIddictApplicationHandler : IRequestHandler<CreateOpenIddictApplicationCommand, Result<CreatedOpenIddictApplicationDto>>
    {
        private readonly IIdentityAdminDbContext _dbContext;
        private readonly ILogger<CreateOpenIddictApplicationHandler> _logger;

        public CreateOpenIddictApplicationHandler(
            IIdentityAdminDbContext dbContext,
            ILogger<CreateOpenIddictApplicationHandler> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<Result<CreatedOpenIddictApplicationDto>> Handle(CreateOpenIddictApplicationCommand request, CancellationToken cancellationToken)
        {
            var clientId = request.ClientId.Trim();
            var clientIdExists = await _dbContext.OpenIddictApplications
                .AsNoTracking()
                .AnyAsync(application => application.ClientId == clientId, cancellationToken);

            if (clientIdExists)
            {
                return Result<CreatedOpenIddictApplicationDto>.Fail("Client id already exists.");
            }

            var clientSecret = request.ClientType.Equals(OpenIddictApplicationConstants.ConfidentialClientType, StringComparison.OrdinalIgnoreCase)
                ? string.IsNullOrWhiteSpace(request.ClientSecret)
                    ? Convert.ToHexString(RandomNumberGenerator.GetBytes(32))
                    : request.ClientSecret.Trim()
                : null;

            var application = OpenIddictApplicationSerialization.CreateApplication(
                clientId,
                request.DisplayName,
                request.ClientType,
                request.ConsentType,
                request.RedirectUris,
                request.PostLogoutRedirectUris,
                request.Permissions,
                request.RequirePkce,
                clientSecret);

            await _dbContext.OpenIddictApplications.AddAsync(application, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var applicationId = application.Id ?? string.Empty;

            _logger.LogInformation(
                "Audit OpenIddict application created for clientId {ClientId} with id {ApplicationId}",
                clientId,
                applicationId);

            return Result<CreatedOpenIddictApplicationDto>.Ok(
                new CreatedOpenIddictApplicationDto(applicationId, clientId, clientSecret),
                "OpenIddict application created.");
        }
    }
}