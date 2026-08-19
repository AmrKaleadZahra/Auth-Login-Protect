using Auth_Login___Protect.BI;
using Auth_Login___Protect.DTOs;
using Auth_Login___Protect.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Auth_Login___Protect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AcountController : ControllerBase
    {
        AccountBI _accountBi;
        JwtTokenService _jwtToken;

        public AcountController(AccountBI account,JwtTokenService jwtToken)
        {
            _accountBi = account;
            _jwtToken = jwtToken;
        }

        [HttpGet]
        public IActionResult Get() 
        {
            return Ok("Hello for every one");
        }

        [HttpPost("register")]
        public async  Task<IActionResult> Register([FromBody] registerDto registerDto)
        {
            try
            {
                
                var user = await _accountBi.SignUpAsync(registerDto);
                if (user != null)
                {
                    return Ok(await _jwtToken.GenerateTokenAsync(user));
                }
                else
                {
                    return BadRequest("Please enter valid information or active your acount");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }

        [HttpPost("login")]
        public async Task<IActionResult> login(loginDto loginDto)
        {
            try
            {
                ApplicationUser user = await _accountBi.LoginAsync(loginDto);
                if (user == null)
                {
                    return Unauthorized();
                }
                return Ok(await _jwtToken.GenerateTokenAsync(user));
            }
            catch(ArgumentNullException ex)
            {
                return Unauthorized("Not Unauthroize for this user");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("comfirm-email")]
        public async Task<IActionResult> Confirm([FromBody] ConfirmationDto confirmationDto)
        {
            try
            {
                var token = await _accountBi.ConfirmEmailAsync(confirmationDto);
                if (token != null)
                {
                    return Ok(token);
                }
                else
                {
                    return BadRequest("Please enter valid information");
                }
            }
            catch(Exception ex) 
            {
                return StatusCode(500, $"internal server error: {ex.Message}");
            }
        }

        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok(new
            {
                message = "Logout successful. Remove the access token from the client."
            });
        }
    }
}
