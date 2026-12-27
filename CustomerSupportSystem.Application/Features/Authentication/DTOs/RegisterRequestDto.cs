using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using System.Text;

namespace CustomerSupportSystem.Application.Features.Authentication.DTOs
{
    public class RegisterRequestDto
    {
        [Required(ErrorMessage ="FullName is Required")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage ="EmailAddress is Required")]
        [EmailAddress(ErrorMessage ="Please Enter Valid Email Address")]
        public string EmailAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone Number is Required")]
        [Phone(ErrorMessage ="Please Enter Valid Phone Number")]
        [RegularExpression(@"^[0-9]{10}$",ErrorMessage ="Phone Number Should be of 10 Digits Only")]
        public string PhoneNumber { get; set;  } = string.Empty;

        [Required(ErrorMessage = "Password is Required")]
        [StringLength(100,MinimumLength =8,ErrorMessage ="Password must be of atleast 8 characters")]
        public string Password { get; set;  } = string.Empty;

        [Required(ErrorMessage ="Confirm Password is Required")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be of atleast 8 characters")]
        [Compare(nameof(Password),ErrorMessage ="Password and Confirm Password Should be match")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
