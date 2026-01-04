using System.ComponentModel.DataAnnotations;
public class CreateUserDto
        {
            [Required]
            public string Name { get; set; } = null!;
            
            [Required]
            [EmailAddress]
            public string Email { get; set; } = null!;
            
            [MinLength(8)]
            public string Password { get; set; } = null!;

            [Required]
            public string Document { get; set; } = null!;
            
            [Required]
            public UserType Type { get; set; }

        }