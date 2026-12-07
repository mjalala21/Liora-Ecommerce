using FluentValidation;
using Liora.Application.DTOs.Auth;
using Liora.Application.Interfaces.Auth;
using Liora.Application.Interfaces.Users;
using Liora.Domain.Enums;
using Liora.Domain.Entities;

using System;
using System.Collections.Generic;
using System.Text;

namespace Liora.Application.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly IValidator<RegisterDto> _registerValidator;
        private readonly IValidator<LoginDto> _loginValidator;

    

    public AuthService(IUserRepository userRepository,
                       IPasswordHasher passwordHasher,
                        ITokenService tokenService,                                                                                                                                                                                                                                                                                              
                        IValidator<RegisterDto> registerValidator,
                        IValidator<LoginDto> loginValidator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var validationResult = await _registerValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var email = dto.Email.Trim().ToLowerInvariant();
            var existingUser = await _userRepository.GetUserByEmailAsync(email);
            if (existingUser != null)
            {
                throw new InvalidOperationException("Email already registered");
            }

            var user = new User
            {
               FullName = dto.FullName.Trim(),
               Email = email,
               PasswordHash = _passwordHasher.HashPassword(dto.Password),
               Role = "Customer",
               Status = UserStatus.Active,
               CreatedAt = DateTime.UtcNow,
            };

            await _userRepository.CreateUserAsync(user);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)


        {

            var validationResult = await _loginValidator.ValidateAsync(dto);

            //Console.WriteLine($"Validation status: {validationResult.IsValid}");
            //Console.WriteLine($"Number of errors: {validationResult.Errors.Count}");

            //foreach (var error in validationResult.Errors)
            //{
            //    Console.WriteLine($"Property: {error.PropertyName}");
            //    Console.WriteLine($"Error: {error.ErrorMessage}");
            //}

            if (!validationResult.IsValid)
            {
  
                throw new ValidationException(validationResult.Errors);
            }
         
            var email = dto.Email.Trim().ToLowerInvariant();

            var user = await _userRepository.GetUserByEmailAsync(email);

            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            if (!_passwordHasher.VerifyPassword(dto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }
            if (user.Status == UserStatus.Blocked)
            {
                throw new UnauthorizedAccessException(
                    "Your account is blocked.");
            }

            if (user.Status == UserStatus.Deleted)
            {
                throw new UnauthorizedAccessException(
                    "Your account has been deleted.");
            }

            var token = _tokenService.GenerateToken(user);
            return new AuthResponseDto
            {
                Token = token,
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };
        }
    }
}
