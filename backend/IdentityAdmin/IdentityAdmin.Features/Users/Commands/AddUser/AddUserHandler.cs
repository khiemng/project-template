using IdentityAdmin.Domain.Users;
using IdentityAdmin.Features.Users.Constants;
using IdentityAdmin.Infrastructure.Services.Email;
using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.SharedKernel.Contexts;
using IdentityAdmin.SharedKernel.Features;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.Features.Users.Commands.AddUser
{
    public class AddUserHandler : IRequestHandler<AddUserCommand, Result<string>>
    {
        private readonly IIdentityAdminDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;

        public AddUserHandler(
            IIdentityAdminDbContext dbContext,
            UserManager<ApplicationUser> userManager,
            IConfiguration config,
            IEmailService emailService)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _config = config;
            _emailService = emailService;
        }

        public async Task<Result<string>> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
            // Need the EF Core execution strategy to support retries around a user-initiated transaction.
            var efDbContext = _dbContext as DbContext ?? throw new InvalidOperationException("IIdentityAdminDbContext must be backed by a DbContext to use execution strategy.");
            var strategy = efDbContext.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _dbContext.BeginTransactionAsync(cancellationToken);

                try
                {
                    var user = new ApplicationUser
                    {
                        UserName = request.UserName,
                        Email = request.Email,
                        FirstName = request.FirstName,
                        LastName = request.LastName,
                        AuthenticationType = AuthenticationTypeConst.Local,
                    };

                    var result = await _userManager.CreateAsync(user);

                    if (!result.Succeeded)
                    {
                        await _dbContext.RollbackTransactionAsync(cancellationToken);
                        return Result<string>.FailWithList(result.Errors.Select(e => e.Description));
                    }

                    if (request is { RoleIds: not null } && request.RoleIds.Count > 0)
                    {
                        // Add roles to user using UserManager
                        var roles = _dbContext.ApplicationRoles
                            .Where(r => request.RoleIds.Contains(r.Id.ToString()))
                            .Select(r => r.Name)
                            .Where(name => name != null)
                            .Cast<string>()
                            .ToList();

                        if (roles.Count > 0)
                        {
                            var addRolesResult = await _userManager.AddToRolesAsync(user, roles);
                            if (!addRolesResult.Succeeded)
                            {
                                await _dbContext.RollbackTransactionAsync(cancellationToken);
                                return Result<string>.FailWithList(addRolesResult.Errors.Select(e => e.Description));
                            }
                        }

                        await _dbContext.SaveChangesAsync(cancellationToken);
                    }

#if !DEBUG
                    var createdUser = await _userManager.FindByIdAsync(user.Id.ToString());
                    if (createdUser != null)
                    {
                        createdUser.EmailConfirmed = true;
                        await _userManager.UpdateAsync(createdUser);
                    }
#else
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var encodedToken = Uri.EscapeDataString(token);

                    var setPasswordUrlBase = _config[AppStrings.ConfigKeys.IdentityServerBaseUrl];
                    var setPasswordUrl = $"{setPasswordUrlBase}/Auth/ResetPassword?email={Uri.EscapeDataString(user.Email)}&token={encodedToken}";

                    var subject = EmailTemplates.Subjects.SetPassword;
                    var body = string.Format(EmailTemplates.Bodies.SetPasswordHtml, setPasswordUrl);

                    await _emailService.SendEmailAsync(user.Email, subject, body);
#endif

                    await _dbContext.CommitTransactionAsync(cancellationToken);
                    return Result<string>.Ok(user.Id.ToString(), AppStrings.Success.UserCreated);
                }
                catch
                {
                    await _dbContext.RollbackTransactionAsync(cancellationToken);
                    throw;
                }
            });
        }
    }
}