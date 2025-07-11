using Interfaces;
using UserBOService.Controllers;

namespace UserBOService.Model
{
  public class AppUser : IAppUser
  {
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    
    public AppUser(int id, string email, string passwordHash)
    {
      Id = id;
      Email = email;
      PasswordHash = passwordHash;
    }
  }
}
