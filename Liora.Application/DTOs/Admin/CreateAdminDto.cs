using System;
using System.Collections.Generic;
using System.Text;
            
namespace Liora.Application.DTOs.Admin
{
    public class CreateAdminDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set;  } = string.Empty;
        public string Password { get; set;  } = string.Empty;
    }
}
