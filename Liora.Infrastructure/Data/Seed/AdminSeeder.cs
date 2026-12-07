using Liora.Application.Interfaces.Auth;
using Liora.Domain.Entities;
using Liora.Domain.Enums;
using Liora.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Liora.Infrastructure.Data.Seed
{
    public class AdminSeeder
    {
        private readonly LioraDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IConfiguration _configuration;

        public AdminSeeder(
            LioraDbContext context,
            IPasswordHasher passwordHasher,
            IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public async Task SeedAsync()
        {
            // Check whether an Admin already exists
            bool adminExists = await _context.Users
                .AnyAsync(u => u.Role == "Admin");

            if (adminExists)
                return;

            // Read Admin details from configuration
            var name = _configuration["InitialAdmin:FullName"];
            var email = _configuration["InitialAdmin:Email"];
            var password = _configuration["InitialAdmin:Password"];

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Initial Admin configuration is missing.");
            }

            var admin = new User
            {
                FullName = name.Trim(),
                Email = email.Trim().ToLowerInvariant(),
                PasswordHash = _passwordHasher.HashPassword(password),
                Role = "Admin",
                Status = UserStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Users.AddAsync(admin);
            await _context.SaveChangesAsync();
        }
    }
}