using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [HttpGet("me")]
        [Authorize(Roles = "User")] 
        public IActionResult GetMyProfile()
        {
            var username = User.Identity.Name;
            return Ok(new { Username = username });
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")] 
        public IActionResult GetAdminData()
        {
            return Ok("Welcome Admin!");
        }
    }
}
