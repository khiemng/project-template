using IdentityAdmin.API.Attributes;
using IdentityAdmin.API.Data.Requests;
using IdentityAdmin.Features.Users.Commands.AddUser;
using IdentityAdmin.Features.Users.Commands.ChangePassword;
using IdentityAdmin.Features.Users.Commands.DeleteUser;
using IdentityAdmin.Features.Users.Commands.UpdateProfile;
using IdentityAdmin.Features.Users.Commands.UpdateUser;
using IdentityAdmin.Features.Users.Commands.UpdateUserAvatar;
using IdentityAdmin.Features.Users.Queries.GetAllUsers;
using IdentityAdmin.Features.Users.Queries.GetUserById;
using IdentityAdmin.Features.Users.Queries.GetUserDetails;
using IdentityAdmin.Features.Users.Queries.GetUserProfile;
using IdentityAdmin.Features.Users.Services.Interfaces;
using IdentityAdmin.SharedKernel.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace IdentityAdmin.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IMediator _mediator;
        private readonly IUserAvatarService _avatarService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(
            IMediator mediator,
            IWebHostEnvironment env,
            IUserAvatarService avatarService,
            ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _env = env;
            _avatarService = avatarService;
            _logger = logger;
        }

        [HttpGet]
        [RbacAuthorize([
            PermissionKeys.IdentityAdmin.UserManagement.Read,
            PermissionKeys.IdentityAdmin.UserManagement.Write,
            PermissionKeys.IdentityAdmin.UserManagement.Delete,
        ])]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllUsersQuery());

            return Ok(result);
        }

        [HttpGet("{id}")]
        [RbacAuthorize([
            PermissionKeys.IdentityAdmin.UserManagement.Read,
            PermissionKeys.IdentityAdmin.UserManagement.Write,
            PermissionKeys.IdentityAdmin.UserManagement.Delete,
        ])]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _mediator.Send(new GetUserByIdQuery
            {
                UserId = id
            });

            return Ok(result);
        }


        [HttpPut("{id}")]
        [RbacAuthorize([
            PermissionKeys.IdentityAdmin.UserManagement.Write,
            PermissionKeys.IdentityAdmin.UserManagement.Delete,
        ])]
        public async Task<IActionResult> Update([FromBody] UpdateUserCommand command)
        {
            var result = await _mediator.Send(command);

            return Ok(result);

        }

        [HttpDelete("{id}")]
        [RbacAuthorize([
            PermissionKeys.IdentityAdmin.UserManagement.Write,
            PermissionKeys.IdentityAdmin.UserManagement.Delete,
        ])]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _mediator.Send(new DeleteUserCommand
            {
                Id = id
            });

            return Ok(result);
        }

        [HttpPut("{id}/profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileCommand command)
        {
            var result = await _mediator.Send(command); 
            
            return Ok(result);
        }

        [HttpGet("{id}/profile")]
        public async Task<IActionResult> GetProfile(string id)
        {
            var result = await _mediator.Send(new GetUserProfileQuery
            {
                Id = id
            });

            return Ok(result);
        }

        [HttpPost("{id}/avatar")]
        [RequestSizeLimit(5_000_000)]
        public async Task<IActionResult> UploadAvatar(string id, IFormFile file)
        {
            var uploadResult = await _avatarService.UploadAvatarAsync(id, file);
            if (!uploadResult.Success)
                return BadRequest(uploadResult.Error);

            var userResult = await _mediator.Send(new GetUserByIdQuery { UserId = new Guid(id) });

            // Delete old avatar file if exists and is not the same as new
            if (userResult.Success && !string.IsNullOrWhiteSpace(userResult.Data?.AvatarUrl))
            {
                var oldFileName = Path.GetFileName(userResult.Data?.AvatarUrl.TrimStart('/'));
                if (!string.IsNullOrEmpty(oldFileName) && oldFileName != uploadResult.FileName)
                {
                    _avatarService.DeleteAvatar(oldFileName);
                }
            }

            var updateUserAvatarResult = await _mediator.Send(new UpdateUserAvatarCommand
            {
                Id = id,
                AvatarUrl = uploadResult.FileName
            });

            if (!updateUserAvatarResult.Succeeded)
                return BadRequest("Set avatar failed.");

            var getUserProfileResult = await _mediator.Send(new GetUserProfileQuery
            {
                Id = id
            });

            return Ok(getUserProfileResult);
        }

        [HttpGet("{id}/avatar")]
        public async Task<IActionResult> GetUserAvatar(string id)
        {
            var result = await _mediator.Send(new GetUserByIdQuery
            {
                UserId = new Guid(id)
            });

            if (result.Data == null || string.IsNullOrWhiteSpace(result.Data.AvatarUrl))
                return NotFound("Avatar not found.");

            var fileName = Path.GetFileName(result.Data.AvatarUrl);
            var avatarFile = _avatarService.GetAvatarFile(fileName);

            if (!avatarFile.HasValue || avatarFile.Value.FileStream == null)
                return NotFound("Avatar file missing.");

            return File(avatarFile.Value.FileStream, avatarFile.Value.ContentType, fileName);
        }

        [HttpDelete("{id}/avatar")]
        public async Task<IActionResult> DeleteAvatar(string id)
        {
            var userResult = await _mediator.Send(new GetUserByIdQuery { UserId = new Guid(id) });

            if (!userResult.Success || userResult.Data == null || string.IsNullOrWhiteSpace(userResult.Data.AvatarUrl))
                return NotFound("Avatar not found.");

            var fileName = Path.GetFileName(userResult.Data.AvatarUrl.TrimStart('/'));
            _avatarService.DeleteAvatar(fileName);

            var updateUserAvatarResult = await _mediator.Send(new UpdateUserAvatarCommand
            {
                Id = id,
                AvatarUrl = null
            });

            if (!updateUserAvatarResult.Succeeded)
                return BadRequest("Delete avatar failed.");

            var getUserProfileResult = await _mediator.Send(new GetUserProfileQuery
            {
                Id = id
            });

            return Ok(getUserProfileResult);
        }

        [HttpPost("{id}/change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.Succeeded)
                return BadRequest("Change password failed.");

            return Ok(result);
        }

        [HttpPost("create-without-password")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateWithoutPassword([FromBody] AddUserRequest request)
        {
            var command = new AddUserCommand
            {
                UserName = request.UserName,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                AuthenticationType = request.AuthenticationType,
                RoleIds = request.RoleIds
            };

            var result = await _mediator.Send(command);
            
            return Ok(result);
        }

        [HttpGet("{id}/details")]
        [RbacAuthorize([
            PermissionKeys.IdentityAdmin.UserManagement.Read,
            PermissionKeys.IdentityAdmin.UserManagement.Write,
            PermissionKeys.IdentityAdmin.UserManagement.Delete,
        ])]
        public async Task<IActionResult> GetUserDetails(Guid id)
        {
            var result = await _mediator.Send(new GetUserDetailsQuery
            {
                UserId = id
            });

            return Ok(result);
        }
    }
}
