using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CustomerSupportSystem.Application.Features.Authentication.DTOs
{
    public class LoginRequestDto
    {
        [Required(ErrorMessage ="Email Address is Required")]
        [EmailAddress(ErrorMessage ="Please Enter Valid Email Address")]
        public string EmailAddress { get; set; } = string.Empty;

        [Required(ErrorMessage ="Password is Required")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be of atleast 8 characters")]
        public string Password { get; set; } = string.Empty;
    }
}
