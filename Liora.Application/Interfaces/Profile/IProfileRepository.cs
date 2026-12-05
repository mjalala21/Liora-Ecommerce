using Liora.Domain.Entities;

namespace Liora.Application.Interfaces.Profile
{
    public interface IProfileRepository
    {
        Task<User?> GetUserByIdAsync(int userId);

        Task UpdateUserAsync(User user);
    }
}