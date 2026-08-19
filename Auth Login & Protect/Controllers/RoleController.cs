using Auth_Login___Protect.BI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Auth_Login___Protect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        RoleBI _roleBI;

        public RoleController(RoleBI role)
        {
            _roleBI = role;
        }

        [Authorize(Roles ="Admin")]
        [HttpPost("Create")]
        public async Task<IActionResult> CreateRole(string role)
        {
            try
            {
                var res = await _roleBI.CreateRoleAsync(role);
                if(res != null) 
                    return Ok("Role created sucssefuy");
                return BadRequest("Can not Create this Role");
            }
            catch (Exception ex)
            {
                return StatusCode(500,$"Internal errol {ex.Message}");
            }
        }

        [Authorize]
        [HttpPost("assign")]
        public async Task<IActionResult> AssignRole(string roleName)
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                var res = await _roleBI.AssignRoleAsync(email, roleName);
                if(res != null)
                    return Ok("Assigment is Done sucssesfully.");
                return BadRequest("Can not assign this role");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }

    }
}
