using FluentValidation;
using Liora.Application.DTOs.Profile;
using Liora.Application.Interfaces.Profile;
using Liora.Application.Interfaces.Auth;
using Liora.Domain.Entities;

namespace Liora.Application.Services.Profile
{
    public class ProfileService : IProfileService
    {
        private readonly IProfileRepository _profileRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IValidator<UpdateProfileDto> _updateValidator;
        private readonly IValidator<ChangePasswordDto> _passwordValidator;

        public ProfileService(
            IProfileRepository profileRepository,
            IPasswordHasher passwordHasher,
            IValidator<UpdateProfileDto> updateValidator,
            IValidator<ChangePasswordDto> passwordValidator)
        {
            _profileRepository = profileRepository;
            _passwordHasher = passwordHasher;
            _updateValidator = updateValidator;
            _passwordValidator = passwordValidator;
        }

        // GET PROFILE
        public async Task<ProfileResponseDto> GetProfileAsync(int userId)
        {
            var user = await _profileRepository.GetUserByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            return MapToDto(user);
        }

        // UPDATE PROFILE
        public async Task<ProfileResponseDto> UpdateProfileAsync(
            int userId, UpdateProfileDto dto)
        {
            await _updateValidator.ValidateAndThrowAsync(dto);

            var user = await _profileRepository.GetUserByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            user.FullName = dto.FullName.Trim();

            await _profileRepository.UpdateUserAsync(user);

            return MapToDto(user);
        }

        // CHANGE PASSWORD
        public async Task ChangePasswordAsync(
            int userId, ChangePasswordDto dto)
        {
            await _passwordValidator.ValidateAndThrowAsync(dto);

            var user = await _profileRepository.GetUserByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            // Verify current password
            var isValid = _passwordHasher.VerifyPassword(
                dto.CurrentPassword, user.PasswordHash);

            if (!isValid)
                throw new InvalidOperationException(
                    "Current password is incorrect.");

            // Hash the new password
            user.PasswordHash = _passwordHasher.HashPassword(
                dto.NewPassword);

            await _profileRepository.UpdateUserAsync(user);
        }

        // MAP ENTITY TO DTO
        private static ProfileResponseDto MapToDto(User user)
        {
            return new ProfileResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            };
        }
    }
} 
