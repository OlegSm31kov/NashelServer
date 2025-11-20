using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using NashelServer.DataBase.Contexts;
using NashelServer.DataBase.Entities;
using NashelServer.Models.DTOs;
using System.Text.Json;
using static NashelServer.Services.AuthorizationService;

namespace NashelServer.Services
{
    public interface IAuthorizationService
    {
        Task<IResult> RegisterAsync(RegisterDto registerDto, CancellationToken cancellationToken);
        Task<LoginResponse> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken);
    }

    public class AuthorizationService : IAuthorizationService
    {
        private readonly MyDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthorizationService(MyDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public class LoginResponse
        {
            public string Token { get; set; }
            public User User { get; set; }
        }

        public async Task<IResult> RegisterAsync(RegisterDto registerDto, CancellationToken cancellationToken)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == registerDto.Email, cancellationToken);

            if (existingUser != null)
            {
                return Results.BadRequest(new { error = "Пользователь с таким email уже существует" });
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = registerDto.Name,
                Email = registerDto.Email,
                Role = registerDto.Role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            var jwtToken = GenerateJwtToken(user);

            return Results.Json(new
            {
                token = jwtToken,
                user = new
                {
                    user.Id,
                    user.Name,
                    user.Email,
                    user.Role
                }
            });
        }


        public async Task<LoginResponse> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == loginDto.Email, cancellationToken);

            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                return null; // Контроллер будет обрабатывать как Unauthorized
            }

            var jwtToken = GenerateJwtToken(user);

            return new LoginResponse
            {
                Token = jwtToken,
                User = new User
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                }
            };
        }


        public string GenerateJwtToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
