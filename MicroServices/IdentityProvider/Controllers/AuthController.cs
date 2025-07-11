using IdentityProvider.Model;
using IdentityProvider.Services;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace IdentityProvider.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class AuthController([FromServices] IHttpClientFactory httpClient) : ControllerBase
  {
    [HttpGet("ping")]
    public ActionResult<string> Ping()
    {
      return "pong";
    }

    public record LoginRequest(string Email);

    [HttpPost("login")]
    public async Task<ActionResult<string>> LoginAsync([FromBody] LoginRequest data)
    {
      AppUser? appUser;
      string email = data.Email;

      // Simulate a login process
      if (string.IsNullOrEmpty(email))
      {
        return BadRequest("Username cannot be empty.");
      }

      var client = httpClient.CreateClient("IdentityProviderClient");
      string jwt = AuthService.GenerateInternalJwt();
      client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);
      var response = await client.GetAsync($"http://localhost:5008/api/appUser/{email}");
      if (!response.IsSuccessStatusCode)
        return StatusCode((int)response.StatusCode, "Failed to call Service B");

      var content = await response.Content.ReadAsStringAsync();
      try
      {
        JsonSerializerOptions options = new()
        {
          PropertyNameCaseInsensitive = true
        };
        appUser = JsonSerializer.Deserialize<AppUser>(content, options);

        if (appUser is null)
          return BadRequest("Invalid user data");
      }
      catch (Exception ex)
      {
        return StatusCode(500, $"Deserialization failed: {ex.Message}");
      }

      // For demonstration purposes, we assume the login is successful
      // In a real application, you would check the username and password against a database or other storage

      var claims = new[]
        {
            new Claim(ClaimTypes.Name, appUser.Email),
            new Claim(ClaimTypes.Role, "User")
        };

      var token = new JwtSecurityToken(
          claims: claims,
          issuer: KeyProvider.KeyProvider.IdentityProviderIssuer,
          expires: DateTime.UtcNow.AddHours(1),
          signingCredentials: new SigningCredentials(
              new SymmetricSecurityKey(KeyProvider.KeyProvider.JwtKey),
              SecurityAlgorithms.HmacSha256)
      );

      var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

      string ret = tokenString;
      return ret;
    }
  }
}
