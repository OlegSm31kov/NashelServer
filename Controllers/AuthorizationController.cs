using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NashelServer.Models.Requests;
using NashelServer.Models.Responses;
using NashelServer.Models.DTOs;
using NashelServer.Services;

namespace NashelServer.Controllers
{
    [ApiController]
    public class AuthorizationController : ControllerBase
    {
        private readonly AuthorizationService _authorizationService;

        public AuthorizationController(AuthorizationService authorizationService)
        {
            _authorizationService = authorizationService;
        }

        [HttpPost("/api/register")]
        public async Task<IResult> RegisterAsync(RegisterDto registerDto, CancellationToken cancellationToken)
        {
            return await _authorizationService.RegisterAsync(registerDto, cancellationToken);
        }


        [HttpPost("/api/login")]
        public async Task<IActionResult> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken)
        {
            var response = await _authorizationService.LoginAsync(loginDto, cancellationToken);

            if (response == null)
            {
                return Unauthorized(new { error = "Invalid email or password" });
            }

            return Ok(response); 
        }
    }

}
