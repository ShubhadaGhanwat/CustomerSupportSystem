using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerSupportSystem.Application.Features.Authentication.Interfaces
{
    internal interface IJwtTokenService
    {
        string GenerateToken(Guid userId,string email,IEnumerable<string> roles);
    }
}
