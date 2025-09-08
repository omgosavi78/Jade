using Microsoft.AspNetCore.Mvc;
using InfoSphere.DTOs;
using InfoSphere.Services;
using Microsoft.AspNetCore.Authorization;

namespace InfoSphere.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("admin/login")]
        public async Task<ActionResult<LoginResponse>> LoginAdmin([FromBody] LoginRequest request)
        {
            var result = await _authService.LoginAdminAsync(request);
            if (result == null)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            return Ok(result);
        }

        [HttpPost("employee/login")]
        public async Task<ActionResult<LoginResponse>> LoginEmployee([FromBody] LoginRequest request)
        {
            var result = await _authService.LoginEmployeeAsync(request);
            if (result == null)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            return Ok(result);
        }

        [HttpPost("validate")]
        public async Task<ActionResult<bool>> ValidateToken([FromBody] string token)
        {
            var isValid = await _authService.ValidateTokenAsync(token);
            return Ok(isValid);
        }

        // Bootstrap endpoint: only succeeds when there are no admins
        [AllowAnonymous]
        [HttpPost("admin/bootstrap")] 
        public async Task<ActionResult> BootstrapAdmin([FromBody] InfoSphere.DTOs.BootstrapAdminRequest request)
        {
            var ok = await _authService.BootstrapFirstAdminAsync(request.Email, request.Password, request.FullName);
            if (!ok)
            {
                return BadRequest(new { message = "Bootstrap is disabled because admins already exist." });
            }
            return Ok(new { message = "Super admin created. You can now log in." });
        }
    }
}

