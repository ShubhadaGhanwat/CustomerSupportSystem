using CustomerSupportSystem.Application.Features.Authentication.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerSupportSystem.Application.Features.Authentication.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
    }
}
