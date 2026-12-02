using System.ComponentModel.DataAnnotations;

namespace lab15_SignUp_Form.Models
{
    public class User
    {
        [Required]
        public string? FullName { get; set; } 

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? Username { get; set; }

        [Required]
        public string? Password { get; set; }

        [Required]
        public string? Gender { get; set; }

        [Required]
        public string? Country { get; set; }
    }
}