using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using System.Threading.Tasks;
using NashelServer.DataBase.Contexts;
using NashelServer.DataBase.Entities;
using NashelServer.Models.DTOs;


namespace NashelServer.Services
{
    public interface IUsersService
    {
        Task<User> GetUserAsync(Guid userId, CancellationToken cancellationToken);
        Task<Guid> CreateUserAsync(RegisterDto RegisterDto, CancellationToken cancellationToken);
        Task<Guid> UpdateUserAsync(User user, CancellationToken cancellationToken);
        Task<Guid> DeleteUserAsync(Guid userId, CancellationToken cancellationToken);
    }


    public class UsersService : IUsersService
    {
        private readonly MyDbContext _context;

        public UsersService(MyDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetUserAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.Users.FindAsync(new object[] { userId }, cancellationToken);
        }


        public async Task<Guid> CreateUserAsync(RegisterDto registerDto, CancellationToken cancellationToken)
        {
            // Создание нового пользователя на основе данных из DTO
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
            return user.Id;
        }

        public async Task<Guid> UpdateUserAsync(User user, CancellationToken cancellationToken)
        {
            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken);
            return user.Id;
        }

        public async Task<Guid> DeleteUserAsync(Guid userId, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FindAsync(new object[] { userId }, cancellationToken);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync(cancellationToken);
            }
            return userId;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync(CancellationToken cancellationToken)
        {
            return await _context.Users.ToListAsync(cancellationToken);
        }

    }
}