using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Webapipractice2.services
{
    public class TokenGenerater
    {
        private readonly IConfiguration _config;
        public TokenGenerater(IConfiguration configuration) { 
            this._config = configuration;
        }

        public string GenerateToken(string UserName, string Password, int tokentypeid)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var tokenExpiry = "";
            if (tokentypeid == 0)
                tokenExpiry = _config.GetSection("Jwt").GetSection("TokenExpiry").Value;
            else
                tokenExpiry = _config.GetSection("Jwt").GetSection("LoginTokenExpiry").Value;

            var claims = new List<Claim> {
       new (JwtRegisteredClaimNames.Name, UserName.ToString()),
        //new (JwtRegisteredClaimNames.Email, email.ToString()),
        new (JwtRegisteredClaimNames.Sub, Password.ToString()),

        new (JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            var token = new JwtSecurityToken(_config["Jwt:Issuer"],
                _config["Jwt:Issuer"],
                claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToInt32(tokenExpiry)),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}

