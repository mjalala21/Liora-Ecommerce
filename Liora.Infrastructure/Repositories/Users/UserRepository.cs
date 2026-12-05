using Liora.Application.Interfaces.Users;
using Liora.Infrastructure.Data;
using Liora.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Liora.Infrastructure.Repositories.Users
{
    public class UserRepository:IUserRepository
    {

        private readonly LioraDbContext _context;

        public UserRepository(LioraDbContext context)
        {
            _context = context;
        }

        public async Task CreateUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            return user;

        }
        public async Task<List<User>> GetAllAdminsAsync()
        {
            return await _context.Users
                .Where(u => u.Role == "Admin")
                .ToListAsync();
        }
        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id);
        }
        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        } 
    }
}
