using IdentityAdmin.API.Attributes;
using IdentityAdmin.Features.Applications.Queries.GetApplicationPermissions;
using IdentityAdmin.Features.Applications.Queries.GetApplicationRolesByApplicationId;
using IdentityAdmin.Features.Applications.Queries.GetApplications;
using IdentityAdmin.Features.Users.Queries.GetRoleAssignmentTree;
using IdentityAdmin.Features.Users.Queries.GetRoles;
using IdentityAdmin.SharedKernel.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityAdmin.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RbacController : Controller
    {
        private readonly IMediator _mediator;

        public RbacController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("rbac-groups")]
        [RbacAuthorize(
            PermissionKeys.IdentityAdmin.UserManagement.Read,
            PermissionKeys.IdentityAdmin.UserManagement.Write,
            PermissionKeys.IdentityAdmin.UserManagement.Delete)]
        public async Task<IActionResult> GetRbacGroups()
        {
            var result = await _mediator.Send(new GetAccessGroupsQuery());

            return Ok(result);
        }

        [HttpGet("rbac-applications/{groupId}")]
        [RbacAuthorize(
            PermissionKeys.IdentityAdmin.UserManagement.Read,
            PermissionKeys.IdentityAdmin.UserManagement.Write,
            PermissionKeys.IdentityAdmin.UserManagement.Delete)]
        public async Task<IActionResult> GetRbacApplications(Guid groupId)
        {
            var result = await _mediator.Send(new GetAccessApplicationsByGroupIdQuery
            {
                GroupId = groupId
            });

            return Ok(result);
        }

        [HttpGet("rbac-permissions/{applicationId}")]
        [RbacAuthorize(
            PermissionKeys.IdentityAdmin.UserManagement.Read,
            PermissionKeys.IdentityAdmin.UserManagement.Write,
            PermissionKeys.IdentityAdmin.UserManagement.Delete)]
        public async Task<IActionResult> GetRbacPermissions(Guid applicationId)
        {
            var result = await _mediator.Send(new GetAccessPermissionsByApplicationIdQuery
            {
                ApplicationId = applicationId
            });

            return Ok(result);
        }

        [HttpGet("rbac-roles")]
        [RbacAuthorize(
            PermissionKeys.IdentityAdmin.UserManagement.Read,
            PermissionKeys.IdentityAdmin.UserManagement.Write,
            PermissionKeys.IdentityAdmin.UserManagement.Delete)]
        public async Task<IActionResult> GetRoles()
        {
            var result = await _mediator.Send(new GetRolesQuery());

            return Ok(result);
        }

        [HttpGet("rbac-role-assignment-tree")]
        [RbacAuthorize(
            PermissionKeys.IdentityAdmin.UserManagement.Read,
            PermissionKeys.IdentityAdmin.UserManagement.Write,
            PermissionKeys.IdentityAdmin.UserManagement.Delete)]
        public async Task<IActionResult> GetRoleAssignmentTree()
        {
            var result = await _mediator.Send(new GetRoleAssignmentTreeQuery());

            return Ok(result);
        }
    }
}
