using System;
using System.Collections.Generic;
using System.Text;

using Liora.Domain.Entities;

namespace Liora.Application.Interfaces.Auth
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
