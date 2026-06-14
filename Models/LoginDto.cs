using System.ComponentModel.DataAnnotations;

namespace College_App.Models
{
    public class LoginDto
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }

        [Required]
        public string Policy {  get; set; }
    }
}
