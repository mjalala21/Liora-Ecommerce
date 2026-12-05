using System;
using System.Collections.Generic;
using System.Text;
using Liora.Domain.Entities;

namespace Liora.Application.Interfaces.Users
{
    public interface IUserRepository
    {
        Task CreateUserAsync(User user);
        Task<User?> GetUserByEmailAsync(string email);
        Task<List<User>> GetAllAdminsAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task UpdateUserAsync(User user);
    }
}
