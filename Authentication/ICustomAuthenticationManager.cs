using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Authentication
{
    public interface ICustomAuthenticationManager
    {
        string Authentication(string Username,  string company);
    }

    public class CustomAuthenticationManager : ICustomAuthenticationManager
    {
        public IConfiguration Configuration { get; }
        public CustomAuthenticationManager(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        public string Authentication(string Username, string company)
        {
            var tokenKey = Configuration.GetSection("TokenKey").Value;
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(tokenKey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim("x-user-id", Username),
                    new Claim("x-company-id", company)
                }),
                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature),
                Issuer = "TheHrPay"
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
