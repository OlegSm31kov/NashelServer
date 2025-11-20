using Microsoft.AspNetCore.Mvc;
using NashelServer.DataBase.Entities;
using NashelServer.Services;
using NashelServer.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace NashelServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin")]
    public class UsersController : ControllerBase
    {
        private readonly UsersService _userService;

        public UsersController(UsersService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsersAsync(CancellationToken cancellationToken)
        {
            var users = await _userService.GetAllUsersAsync(cancellationToken);
            return Ok(users);
        }

        [HttpPost("[action]")]
        public async Task<ActionResult<Guid>> CreateUserAsync(RegisterDto registerDto, CancellationToken cancellationToken)
        {
            var userId = await _userService.CreateUserAsync(registerDto, cancellationToken);
            return Ok(userId);
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<User>> GetUserAsync(Guid userId, CancellationToken cancellationToken)
        {
            var user = await _userService.GetUserAsync(userId, cancellationToken);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPut("[action]")]
        public async Task<ActionResult<Guid>> UpdateUserAsync(User user, CancellationToken cancellationToken)
        {
            var userId = await _userService.UpdateUserAsync(user, cancellationToken);
            return Ok(userId);
        }

        [HttpDelete("[action]")]
        public async Task<ActionResult<Guid>> DeleteUserAsync(Guid userId, CancellationToken cancellationToken)
        {
            var deletedUserId = await _userService.DeleteUserAsync(userId, cancellationToken);
            return Ok(deletedUserId);
        }
    }

}
