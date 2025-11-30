using System.ComponentModel.DataAnnotations;

namespace WebApplication9.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } = "User";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class RegisterDto
    {
        [Required (ErrorMessage ="The Name Required")]
        public string Name { get; set; } 
        [Required(ErrorMessage = "The Email Required")]
        [EmailAddress (ErrorMessage ="Plz Enter As ex@x.com")]
        
        public string Email { get; set; } 
        [Required(ErrorMessage = "The Passwoed Required")]
        [MinLength(6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } 
    }

    public class LoginDto
    {
        [Required]
        [EmailAddress]
        
        public string Email { get; set; } 
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }

    public class UserProfileDto
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Email { get; set; } 
        public string Role { get; set; }
    }
}
