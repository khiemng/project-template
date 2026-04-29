using IdentityAdmin.Domain.Users;
using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.Features.Users.Commands.UpdateUser
{
    public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, Result<string>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IIdentityAdminDbContext _dbContext;

        public UpdateUserHandler(
            UserManager<ApplicationUser> userManager,
            IIdentityAdminDbContext dbContext)
        {
            _userManager = userManager;
            _dbContext = dbContext;
        }

        public async Task<Result<string>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id == request.Id);

            if (user == null)
                return Result<string>.Fail(AppStrings.Errors.UserNotFound);

            user.Email = request.Email;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;

            if (request.RoleIds != null)
            {
                var roles = await _dbContext.ApplicationRoles
                    .Where(r => request.RoleIds.Contains(r.Id))
                    .Select(r => r.Name)
                    .Where(name => name != null)
                    .Cast<string>()
                    .ToListAsync(cancellationToken);

                var currentRoles = await _userManager.GetRolesAsync(user);

                if (currentRoles.Any())
                {
                    var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    if (!removeResult.Succeeded)
                        return Result<string>.Fail(string.Join("; ", removeResult.Errors.Select(e => e.Description)));
                }

                if (roles.Count != 0)
                {
                    var addResult = await _userManager.AddToRolesAsync(user, roles);
                    if (!addResult.Succeeded)
                        return Result<string>.Fail(string.Join("; ", addResult.Errors.Select(e => e.Description)));
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return Result<string>.Fail(string.Join("; ", updateResult.Errors.Select(e => e.Description)));

            return Result<string>.Ok(user.Id.ToString(), AppStrings.Success.UserUpdated);
        }
    }
}
