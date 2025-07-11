using UserBOService.Model;

namespace UserBOService.Services
{
  public class AppUserService
  {
    private static int nextId = 1;
    private readonly List<AppUser> users = [];

    public AppUserService()
    {
      CreateUser("admin@admin.cz");
    }

    internal IEnumerable<AppUser> GetAllUsers()
    {
      return [.. users];
    }

    internal AppUser GetByEmail(string email)
    {
      static bool compareInvariant(string a, string b)
        => string.Compare(a, b, StringComparison.InvariantCultureIgnoreCase) == 0;
      return users.FirstOrDefault(u => compareInvariant(email, u.Email)) ?? CreateUser(email);
    }

    private AppUser CreateUser(string email)
    {
      lock (this)
      {
        AppUser appUser = new(nextId++, email, string.Empty);
        users.Add(appUser);
        return appUser;
      }
    }
  }
}
