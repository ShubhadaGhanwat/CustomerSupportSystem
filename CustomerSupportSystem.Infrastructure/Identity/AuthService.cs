using CustomerSupportSystem.Application.Features.Authentication.DTOs;
using CustomerSupportSystem.Application.Features.Authentication.Interfaces;
using CustomerSupportSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using System.Collections.Generic;


namespace CustomerSupportSystem.Infrastructure.Identity
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtTokenService _jwtTokenService;
        public AuthService(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManage, IJwtTokenService jwtTokenService)
        {
          _userManager= userManager;
          _signInManager= signInManager;
           _jwtTokenService= jwtTokenService;
        }
        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
        {
            //Find User By Email

            var user = await _userManager.FindByEmailAsync(dto.EmailAddress);
            if (user == null)
            {
                throw new Exception("EmailAddress Does not Exist");
            }

            //check account status

            if (!user.IsActive)
            {
                throw new Exception("Your Account is Inactive");
            }

            //check Password

            var result = await _signInManager.CheckPasswordSignInAsync(
                user, dto.Password, false);
            if (!result.Succeeded)
            {
                throw new Exception("Invalid Password");
            }

            //Get User Role
            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Any())
            {
                throw new Exception("User has no Assigned Role");           }
            var response = new AuthResponseDto();
            response.UserId = user.Id;
            response.FullName = user.FullName;
            response.EmailAddress = user.Email;
            response.Role = roles.FirstOrDefault() ?? "Customer";
            response.Token = string.Empty;

            return response;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
        {
            //check if email address exists

            var existingUser = await _userManager.FindByEmailAsync(dto.EmailAddress);
            if(existingUser != null)
            {
                throw new Exception("EmailAddress Already Regsitered");
            }

            //create new user

            var user = new ApplicationUser();
            user.UserName = dto.EmailAddress;
            user.Email = dto.EmailAddress;
            user.FullName = dto.FullName;
            user.ContactNumber = dto.PhoneNumber;
            user.IsActive = true;
            user.CreatedAt = DateTime.UtcNow;

            //save user in database

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                throw new Exception("User Registration Failed");
            }

            //assign customer role

            var roleResult = await _userManager.AddToRoleAsync(user, "Customer");
            if (!roleResult.Succeeded)
            {
                throw new Exception("Role Assignment Failed");
            }

            //Return User Details

            var response = new AuthResponseDto();
            response.UserId = user.Id;
            response.FullName = dto.FullName;
            response.EmailAddress = dto.EmailAddress;
            response.Role = "Customer";
            response.Token = string.Empty;

            return response;
        }
    }
}
