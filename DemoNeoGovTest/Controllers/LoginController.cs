using DemoNeoGovTest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DemoNeoGovTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public LoginController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [HttpPost("Login")]
        public ActionResult<LoginResponseDTO> Login([FromBody] LoginDTO model)
        {
            if (!ModelState.IsValid) {
                return BadRequest("Please provide valid login details.");
            }
            byte[] key = null;
            string audience = string.Empty;
            string issuer = string.Empty;
            if (model.Policy == "L")
            {
                issuer = _configuration.GetValue<string>("LocalIssuer");
                audience = _configuration.GetValue<string>("LocalAudience");
                key = Encoding.ASCII.GetBytes(_configuration.GetValue<string>("JWTSecretforLocal")); ;
            }
            else if (model.Policy == "M")
            {
                // use configuration keys (key names), not values
                issuer = _configuration.GetValue<string>("MicrosoftIssuer");
                audience = _configuration.GetValue<string>("MicrosoftAudience");
                key = Encoding.ASCII.GetBytes(_configuration.GetValue<string>("JWTSecretforMircrosoft")); ;
            }
            else
            {
                issuer = _configuration.GetValue<string>("GoogleIssuer");
                audience = _configuration.GetValue<string>("GoogleAudience");
                key = Encoding.ASCII.GetBytes(_configuration.GetValue<string>("JWTSecretforGoogle")); ;
            }
            LoginResponseDTO response = new LoginResponseDTO() { Username = model.Username };
            if (model.Username == "admin" && model.Password == "admin") { 
                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenDescriptor = new SecurityTokenDescriptor()
                {
                    Subject = new System.Security.Claims.ClaimsIdentity(new Claim[]
                    {
                        //username claim
                       new Claim(ClaimTypes.Name, model.Username),
                       //admin role claim
                       new Claim(ClaimTypes.Role, "Admin")
                    }),
                    Expires = DateTime.Now.AddHours(4),
                    SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha512Signature)

                };
                // include issuer and audience so validation can succeed
                tokenDescriptor.Issuer = issuer;
                tokenDescriptor.Audience = audience;

                var token = tokenHandler.CreateToken(tokenDescriptor);
                response.token = tokenHandler.WriteToken(token);

            }
            else
            {
                return Ok("Invalid username or password.");
            }

          return Ok(response);


        }
    }

    
}
