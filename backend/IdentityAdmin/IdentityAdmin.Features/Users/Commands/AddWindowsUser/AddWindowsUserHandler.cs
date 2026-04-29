using IdentityAdmin.Domain.Users;
using IdentityAdmin.Features.Users.Constants;
using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.DirectoryServices.AccountManagement;

namespace IdentityAdmin.Features.Users.Commands.AddWindowsUser
{
    public class AddWindowsUserHandler : IRequestHandler<AddWindowsUserCommand, Result<string>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public AddWindowsUserHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Result<string>> Handle(AddWindowsUserCommand request, CancellationToken cancellationToken)
        {
            if (!OperatingSystem.IsWindows())
                return Result<string>.Fail(AppStrings.Errors.WindowsOnlyOperation);

            var windowsUser = await _userManager.FindByNameAsync(request.UserName);

            if (windowsUser == null)
            {
                string? email = null;
                if (OperatingSystem.IsWindows())
                {
                    using var context = new PrincipalContext(ContextType.Domain);
                    var userPrincipal = UserPrincipal.FindByIdentity(context, request.UserName);
                    email = userPrincipal?.EmailAddress;
                }

                var user = new ApplicationUser
                {
                    UserName = request.UserName,
                    NormalizedUserName = request.UserName.ToUpper(),
                    EmailConfirmed = true,
                    Email = email,
                    AuthenticationType = AuthenticationTypeConst.Windows
                };
                
                await _userManager.CreateAsync(user);


                return Result<string>.Ok(user.Id.ToString());
            }

            return Result<string>.Ok(windowsUser.Id.ToString());
        }
    }
}
