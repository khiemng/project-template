using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.Extensions.Logging;
using OpenIddict.Abstractions;

namespace IdentityAdmin.Features.ClientApplications.Commands.DeleteOpenIddictApplication
{
    public class DeleteOpenIddictApplicationHandler : IRequestHandler<DeleteOpenIddictApplicationCommand, Result>
    {
        private readonly IOpenIddictApplicationManager _applicationManager;
        private readonly ILogger<DeleteOpenIddictApplicationHandler> _logger;

        public DeleteOpenIddictApplicationHandler(
            IOpenIddictApplicationManager applicationManager,
            ILogger<DeleteOpenIddictApplicationHandler> logger)
        {
            _applicationManager = applicationManager;
            _logger = logger;
        }

        public async Task<Result> Handle(DeleteOpenIddictApplicationCommand request, CancellationToken cancellationToken)
        {
            var application = await _applicationManager.FindByIdAsync(request.Id, cancellationToken);
            if (application == null)
            {
                return Result.Fail("OpenIddict application not found.");
            }

            var clientId = await _applicationManager.GetClientIdAsync(application, cancellationToken) ?? string.Empty;
            await _applicationManager.DeleteAsync(application, cancellationToken);

            _logger.LogInformation(
                "Audit OpenIddict application deleted for id {ApplicationId} and clientId {ClientId}",
                request.Id,
                clientId);

            return Result.Ok("OpenIddict application deleted.");
        }
    }
}