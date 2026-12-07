using Microsoft.AspNetCore.Mvc;
using TechnicalAssesment.Api.DTOs;
using TechnicalAssesment.Api.Interfaces;

namespace TechnicalAssesment.Api.Controllers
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

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
           var response = await _authService.RegisterAsync(request);

            return StatusCode(201, response);
        }
    }
}
