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
            PermissionKeys.IdentityAdmin.ApplicationManagement.Read
        )]
        public async Task<IActionResult> GetAll([FromQuery] GetOpenIddictApplicationsQuery query)
        {
            var result = await _mediator.Send(query);

            return Ok(result);
        }

        [HttpGet("{id}")]
        [RbacAuthorize(
            PermissionKeys.IdentityAdmin.ApplicationManagement.Read
        )]
        public async Task<IActionResult> GetById(string id)
        {
            var result = await _mediator.Send(new GetOpenIddictApplicationByIdQuery { Id = id });

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        [HttpPost]
        [RbacAuthorize(
            PermissionKeys.IdentityAdmin.ApplicationManagement.Write
        )]
        public async Task<IActionResult> Create([FromBody] CreateOpenIddictApplicationCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }

        [HttpPut("{id}")]
        [RbacAuthorize(
            PermissionKeys.IdentityAdmin.ApplicationManagement.Write
        )]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateOpenIddictApplicationCommand command)
        {
            command.Id = id;

            var result = await _mediator.Send(command);
            if (!result.Success)
            {
                var statusCode = result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)
                    ? StatusCodes.Status404NotFound
                    : StatusCodes.Status400BadRequest;

                return StatusCode(statusCode, result);
            }

            return Ok(result);
        }

        [HttpDelete("{id}")]
        [RbacAuthorize(PermissionKeys.IdentityAdmin.ApplicationManagement.Delete)]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _mediator.Send(new DeleteOpenIddictApplicationCommand { Id = id });
            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
    }
}