using IdentityAdmin.Features.Users.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace IdentityAdmin.API.Attributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class RbacAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _requiredPermissions;

        public RbacAuthorizeAttribute(params string[] requiredPermissions)
        {
            _requiredPermissions = requiredPermissions ?? Array.Empty<string>();
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            if (!user.Identity?.IsAuthenticated ?? true)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var permissionService = context.HttpContext.RequestServices.GetService<IUserPermissionService>();
            if (permissionService == null)
            {
                context.Result = new StatusCodeResult(500);
                return;
            }

            if (!Guid.TryParse(userId, out var userGuid))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var permissionsTask = permissionService.GetUserPermissionsAsync(userGuid);
            permissionsTask.Wait();
            var userPermissions = permissionsTask.Result;

            bool hasAccess = _requiredPermissions.Any(rp => userPermissions.Contains(rp));

            if (!hasAccess)
            {
                context.Result = new ForbidResult();
            }
        }
    }
}
