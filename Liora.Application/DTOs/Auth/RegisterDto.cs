using System;
using System.Collections.Generic;
using System.Text;

namespace Liora.Application.DTOs.Auth
{
    public class RegisterDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email {  get; set; } = string.Empty;
        public string Password {  get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
