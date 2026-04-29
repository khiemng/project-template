using IdentityAdmin.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.Web.Controllers
{
    [ApiController]
    [Route("test")]
    public class TestController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public TestController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("emails")]
        public async Task<IActionResult> GetUserEmails()
        {
            var emails = await _userManager.Users
                .AsNoTracking()
                .Where(user => !string.IsNullOrWhiteSpace(user.Email))
                .Select(user => user.Email!)
                .ToListAsync();

            return Ok(emails);
        }
    }
}
