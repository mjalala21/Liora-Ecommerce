using FluentValidation;
using Liora.Application.DTOs.Admin;
using Liora.Application.Interfaces.Admin;
using Liora.Application.Interfaces.Auth;
using Liora.Application.Interfaces.Users;
using Liora.Domain.Entities;
using Liora.Domain.Enums;

namespace Liora.Application.Services.Admin
{
    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IValidator<CreateAdminDto> _validator;
        private readonly IValidator<UpdateAdminStatusDto> _updateStatusValidator;

        public AdminService(
      IUserRepository userRepository,
      IPasswordHasher passwordHasher,
      IValidator<CreateAdminDto> validator,
      IValidator<UpdateAdminStatusDto> updateStatusValidator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _validator = validator;
            _updateStatusValidator = updateStatusValidator;
        }

        public async Task CreateAdminAsync(CreateAdminDto dto)
        {
            // 1. Validate incoming data
            var validationResult = await _validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            // 2. Normalize email
            var email = dto.Email.Trim().ToLowerInvariant();

            // 3. Check whether email already exists
            var existingUser = await _userRepository.GetUserByEmailAsync(email);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    "Email is already registered.");
            }

            // 4. Create Admin entity
            var admin = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                PasswordHash = _passwordHasher.HashPassword(dto.Password),
                Role = "Admin",
                Status = UserStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            // 5. Save Admin in database
            await _userRepository.CreateUserAsync(admin);
        }

        public async Task<List<AdminResponseDto>> GetAllAdminsAsync()
        {
            // Get all Admin users from the database
            var admins = await _userRepository.GetAllAdminsAsync();

            // Convert User entities into AdminResponseDto objects
            var response = admins.Select(admin => new AdminResponseDto
            {
                Id = admin.Id,
                FullName = admin.FullName,
                Email = admin.Email,
                Role = admin.Role,
                Status = admin.Status.ToString(),
                CreatedAt = admin.CreatedAt
            }).ToList();

            return response;
        }
        public async Task UpdateAdminStatusAsync(
    int adminId,
    UpdateAdminStatusDto dto,
    int currentAdminId)
        {
            // Validate the request status
            var validationResult = await _updateStatusValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            if (adminId == currentAdminId)
            {
                throw new InvalidOperationException(
                    "You cannot change your own account status.");
            }

            // Prevent an Admin from blocking their own account
     //       if (adminId == currentAdminId &&
     //(dto.Status.Equals("Blocked", StringComparison.OrdinalIgnoreCase) ||
     // dto.Status.Equals("Deleted", StringComparison.OrdinalIgnoreCase)))
     //       {
     //           throw new InvalidOperationException(
     //               "You cannot block or delete your own account.");
     //       }

            // Find the Admin
            var admin = await _userRepository.GetUserByIdAsync(adminId);

            if (admin == null || admin.Role != "Admin")
                throw new KeyNotFoundException("Admin not found.");

            // Update status
            admin.Status = Enum.Parse<UserStatus>(dto.Status, true);

            await _userRepository.UpdateUserAsync(admin);
        }
    }
}
