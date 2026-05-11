using System.Security.Cryptography;
using IdentityAdmin.Features.ClientApplications.Contracts;
using IdentityAdmin.Features.ClientApplications.Support;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.Extensions.Logging;
using OpenIddict.Abstractions;

namespace IdentityAdmin.Features.ClientApplications.Commands.CreateOpenIddictApplication
{
    public class CreateOpenIddictApplicationHandler : IRequestHandler<CreateOpenIddictApplicationCommand, Result<CreatedOpenIddictApplicationDto>>
    {
        private readonly IOpenIddictApplicationManager _applicationManager;
        private readonly ILogger<CreateOpenIddictApplicationHandler> _logger;

        public CreateOpenIddictApplicationHandler(
            IOpenIddictApplicationManager applicationManager,
            ILogger<CreateOpenIddictApplicationHandler> logger)
        {
            _applicationManager = applicationManager;
            _logger = logger;
        }

        public async Task<Result<CreatedOpenIddictApplicationDto>> Handle(CreateOpenIddictApplicationCommand request, CancellationToken cancellationToken)
        {
            var existingApplication = await _applicationManager.FindByClientIdAsync(request.ClientId, cancellationToken);
            if (existingApplication != null)
            {
                return Result<CreatedOpenIddictApplicationDto>.Fail("Client id already exists.");
            }

            var clientSecret = request.ClientType.Equals(OpenIddictApplicationConstants.ConfidentialClientType, StringComparison.OrdinalIgnoreCase)
                ? string.IsNullOrWhiteSpace(request.ClientSecret)
                    ? Convert.ToHexString(RandomNumberGenerator.GetBytes(32))
                    : request.ClientSecret.Trim()
                : null;

            var descriptor = new OpenIddictApplicationDescriptor
            {
                ClientId = request.ClientId.Trim(),
                DisplayName = request.DisplayName.Trim(),
                ClientType = request.ClientType.Trim().ToLowerInvariant(),
                ConsentType = request.ConsentType.Trim().ToLowerInvariant()
            };

            if (!string.IsNullOrWhiteSpace(clientSecret))
            {
                descriptor.ClientSecret = clientSecret;
            }

            foreach (var redirectUri in request.RedirectUris.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                descriptor.RedirectUris.Add(new Uri(redirectUri));
            }

            foreach (var postLogoutRedirectUri in request.PostLogoutRedirectUris.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                descriptor.PostLogoutRedirectUris.Add(new Uri(postLogoutRedirectUri));
            }

            descriptor.Permissions.UnionWith(request.Permissions
                .Where(permission => !string.IsNullOrWhiteSpace(permission))
                .Select(permission => permission.Trim()));

            if (request.RequirePkce)
            {
                descriptor.Requirements.Add(OpenIddictApplicationConstants.ProofKeyRequirement);
            }

            await _applicationManager.CreateAsync(descriptor, cancellationToken);

            var createdApplication = await _applicationManager.FindByClientIdAsync(request.ClientId, cancellationToken);
            var applicationId = createdApplication == null
                ? string.Empty
                : await _applicationManager.GetIdAsync(createdApplication, cancellationToken) ?? string.Empty;

            _logger.LogInformation(
                "Audit OpenIddict application created for clientId {ClientId} with id {ApplicationId}",
                request.ClientId,
                applicationId);

            return Result<CreatedOpenIddictApplicationDto>.Ok(
                new CreatedOpenIddictApplicationDto(applicationId, request.ClientId, clientSecret),
                "OpenIddict application created.");
        }
    }
}