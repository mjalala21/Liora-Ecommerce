using Liora.Application.DTOs.Profile;

namespace Liora.Application.Interfaces.Profile
{
    public interface IProfileService
    {
        Task<ProfileResponseDto> GetProfileAsync(int userId);

        Task<ProfileResponseDto> UpdateProfileAsync(
            int userId, UpdateProfileDto dto);

        Task ChangePasswordAsync(
            int userId, ChangePasswordDto dto);
    }
}
