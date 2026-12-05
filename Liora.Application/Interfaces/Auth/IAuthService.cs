using Liora.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace Liora.Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
    }
}
