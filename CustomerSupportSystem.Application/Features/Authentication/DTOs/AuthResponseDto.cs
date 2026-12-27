using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerSupportSystem.Application.Features.Authentication.DTOs
{
    public class AuthResponseDto
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}
