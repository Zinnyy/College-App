using College_App.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace College_App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _config;
        public LoginController(IConfiguration config)
        {
           _config = config;
        }
        [HttpPost]
        public ActionResult Login(LoginDto login)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Please provide username and password");
            }
            var keys = Encoding.ASCII.GetBytes(_config.GetValue<string>("JWTSecret"));
            var googleKey = Encoding.ASCII.GetBytes(_config.GetValue<string>("JWTSecretGoogle"));
            var microsoftKey = Encoding.ASCII.GetBytes(_config.GetValue<string>("JWTSecretMicrosoft"));

            LoginResponseDto response = new() { Email = login.Email};
            string audience = string.Empty;
            string issuer = string.Empty;
            byte[] key = null;
            if (login.Policy == "Local")
            {
                issuer = _config.GetValue<string>("LocalIssuer");
                audience = _config.GetValue<string>("LocalAudience");
                key = Encoding.ASCII.GetBytes(_config.GetValue<string>("JWTSecret"));
            }
            else if (login.Policy == "Google")
            {
                issuer = _config.GetValue<string>("GoogleIssuer");
                audience = _config.GetValue<string>("GoogleAudience");
                key = Encoding.ASCII.GetBytes(_config.GetValue<string>("JWTSecretGoogle"));
            }
            else if (login.Policy == "Microsoft")
            {
                issuer = _config.GetValue<string>("MicrosoftIssuer");
                audience = _config.GetValue<string>("MicrosoftAudience");
                key = Encoding.ASCII.GetBytes(_config.GetValue<string>("JWTSecretMicrosoft"));
            }

            if (login.Email == "Emmanuelanu@gmail.com" && login.Password == "1234")
            {
                //var key = Encoding.ASCII.GetBytes(_config.GetValue<string>("JWTSecret"));
                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenDescriptor = new SecurityTokenDescriptor()
                {
                    Audience = audience,
                    Issuer = issuer,
                    Subject = new System.Security.Claims.ClaimsIdentity(new Claim[]
                    {
                        //username
                        new Claim(ClaimTypes.Email, login.Email),
                        //Role
                        new Claim(ClaimTypes.Role, "Admin")
                    }),
                    Expires = DateTime.Now.AddHours(4),
                    SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha512Signature),
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);
                response.token = tokenHandler.WriteToken(token);
                response.Audience = audience;
                response.Issuer = issuer;
            }
            else
            {
                return BadRequest("incorrect password or email");
            }
            return Ok(response); 
        }
    }
}
