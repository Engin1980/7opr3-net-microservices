
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace IdentityProvider.Services
{
  public class AuthService
  {
    internal static string GenerateInternalJwt()
    {
      var claims = new[]
        {
            new Claim(ClaimTypes.Name, "AuthService"),
            new Claim(ClaimTypes.Role, "User")
        };

      var token = new JwtSecurityToken(
          claims: claims,
          expires: DateTime.UtcNow.AddHours(1),
          signingCredentials: new SigningCredentials(
              new SymmetricSecurityKey(KeyProvider.KeyProvider.JwtIdentityKey),
              SecurityAlgorithms.HmacSha256)
      );

      var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
      return tokenString;
    }
  }
}
