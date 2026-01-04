using System.ComponentModel.DataAnnotations;

namespace TestPicPay.DTOs
{
    public class LoginRequest
    {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = null!;
            
            [MinLength(8)]
            public string Password { get; set; } = null!;

    }
}