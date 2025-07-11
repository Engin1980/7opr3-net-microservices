using Interfaces;

namespace IdentityProvider.Model
{
  public class AppUser : IAppUser
  {
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
  }
}
