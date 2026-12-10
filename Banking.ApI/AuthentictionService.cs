using System.Security.Claims;
using System.Text;

using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace Banking.ApI
{
    public class AuthentictionService
    {
        public string? GenerateToken()
        {
            List<Claim> newclaims = new List<Claim>()
                    {
                        new Claim(ClaimTypes.Name , "Madan"),
                        new Claim(ClaimTypes.HomePhone , "72041850##"),
                        new Claim(ClaimTypes.Email , "madan@gmail.com"),
                        new Claim(ClaimTypes.Country , "India"),
                        new Claim(ClaimTypes.Role ,   "SuperAdmin")
                    };

            //your password
            //var Key = "AQW1234567";  //128 bits atelates yiour key should be

            var Key = "MISARD-Banking-Demo-Secret-Key-2026";
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));

            //algoritham
            var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            //token
            //claims , signaturekey
            var JWTTokenObject = new JwtSecurityToken(
                issuer: "MIsard.AuthenticationServer",
                audience: "Misard.Step8",
                claims: newclaims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
                );

            string str = new JwtSecurityTokenHandler().WriteToken(JWTTokenObject);

            return str;
        }
    }
}
