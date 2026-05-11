using System.Security.Claims;
using IdentityAdmin.API.Attributes;
using IdentityAdmin.Features.ClientApplications.Commands.CreateOpenIddictApplication;
using IdentityAdmin.Features.ClientApplications.Commands.DeleteOpenIddictApplication;
using IdentityAdmin.Features.ClientApplications.Commands.UpdateOpenIddictApplication;
using IdentityAdmin.Features.ClientApplications.Queries.GetOpenIddictApplicationById;
using IdentityAdmin.Features.ClientApplications.Queries.GetOpenIddictApplications;
using IdentityAdmin.SharedKernel.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityAdmin.API.Controllers
{
    [ApiController]
    [Route("api/client-applications")]
    [Authorize]
    public class ClientApplicationsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ClientApplicationsController> _logger;

        public ClientApplicationsController(
            IMediator mediator,
            ILogger<ClientApplicationsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        [RbacAuthorize(
            PermissionKeys.IdentityAdmin.ApplicationManagement.Read,
            PermissionKeys.IdentityAdmin.ApplicationManagement.Write,
            PermissionKeys.IdentityAdmin.ApplicationManagement.Delete)]
        public async Task<IActionResult> GetAll([FromQuery] GetOpenIddictApplicationsQuery query)
        {
            var result = await _mediator.Send(query);

            _logger.LogInformation(
                "Audit OpenIddict application list requested by {UserId} for page {Page} and pageSize {PageSize}",
                GetCurrentUserId(),
                query.Page,
                query.PageSize);

            return Ok(result);
        }

        [HttpGet("{id}")]
        [RbacAuthorize(
            PermissionKeys.IdentityAdmin.ApplicationManagement.Read,
            PermissionKeys.IdentityAdmin.ApplicationManagement.Write,
            PermissionKeys.IdentityAdmin.ApplicationManagement.Delete)]
        public async Task<IActionResult> GetById(string id)
        {
            var result = await _mediator.Send(new GetOpenIddictApplicationByIdQuery { Id = id });

            if (!result.Success)
            {
                return NotFound(result);
            }

            _logger.LogInformation(
                "Audit OpenIddict application detail requested by {UserId} for id {ApplicationId}",
                GetCurrentUserId(),
                id);

            return Ok(result);
        }

        [HttpPost]
        [RbacAuthorize(
            PermissionKeys.IdentityAdmin.ApplicationManagement.Write,
            PermissionKeys.IdentityAdmin.ApplicationManagement.Delete)]
        public async Task<IActionResult> Create([FromBody] CreateOpenIddictApplicationCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.Success)
            {
                _logger.LogWarning(
                    "Audit OpenIddict application create failed for user {UserId} and clientId {ClientId}: {Message}",
                    GetCurrentUserId(),
                    command.ClientId,
                    result.Message);
                return BadRequest(result);
            }

            _logger.LogInformation(
                "Audit OpenIddict application created by {UserId} for clientId {ClientId}",
                GetCurrentUserId(),
                command.ClientId);

            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }

        [HttpPut("{id}")]
        [RbacAuthorize(
            PermissionKeys.IdentityAdmin.ApplicationManagement.Write,
            PermissionKeys.IdentityAdmin.ApplicationManagement.Delete)]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateOpenIddictApplicationCommand command)
        {
            command.Id = id;

            var result = await _mediator.Send(command);
            if (!result.Success)
            {
                var statusCode = result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)
                    ? StatusCodes.Status404NotFound
                    : StatusCodes.Status400BadRequest;

                _logger.LogWarning(
                    "Audit OpenIddict application update failed for user {UserId} and id {ApplicationId}: {Message}",
                    GetCurrentUserId(),
                    id,
                    result.Message);

                return StatusCode(statusCode, result);
            }

            _logger.LogInformation(
                "Audit OpenIddict application updated by {UserId} for id {ApplicationId}",
                GetCurrentUserId(),
                id);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        [RbacAuthorize(PermissionKeys.IdentityAdmin.ApplicationManagement.Delete)]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _mediator.Send(new DeleteOpenIddictApplicationCommand { Id = id });
            if (!result.Success)
            {
                _logger.LogWarning(
                    "Audit OpenIddict application delete failed for user {UserId} and id {ApplicationId}: {Message}",
                    GetCurrentUserId(),
                    id,
                    result.Message);
                return NotFound(result);
            }

            _logger.LogInformation(
                "Audit OpenIddict application deleted by {UserId} for id {ApplicationId}",
                GetCurrentUserId(),
                id);

            return Ok(result);
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";
        }
    }
}