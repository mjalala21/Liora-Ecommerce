using Liora.Application.Interfaces.Profile;
using Liora.Domain.Entities;
using Liora.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Liora.Infrastructure.Repositories.Profile
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly LioraDbContext _context;

        public ProfileRepository(LioraDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);

            await _context.SaveChangesAsync();
        }
    }
}  
