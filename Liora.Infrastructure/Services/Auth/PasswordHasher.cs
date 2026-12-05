using System;
using System.Collections.Generic;
using System.Text;

using Liora.Application.Interfaces.Auth;
using Microsoft.AspNetCore.Identity;

namespace Liora.Infrastructure.Services.Auth
{
    public class PasswordHasher : IPasswordHasher
    {
        private readonly PasswordHasher<object> _hasher = new();

        public string HashPassword(string password)
        {
            return _hasher.HashPassword(null!, password);
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            var result = _hasher.VerifyHashedPassword(
                null!,
                passwordHash,
                password
            );

            return result != PasswordVerificationResult.Failed;
        }
    }
}