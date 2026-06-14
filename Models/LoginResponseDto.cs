namespace College_App.Models
{
    public class LoginResponseDto
    {
        public string Email { get; set; }
        public string token { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
    }
}
