using Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UserBOService.Model;
using UserBOService.Services;

namespace UserBOService.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class AppUserController(
    [FromServices] AppUserService appUserService)
  {

    [HttpGet("{email}")]
    public IAppUser Get(string email)
    {
      IAppUser ret = appUserService.GetByEmail(email);
      return ret;
    }

    [HttpGet]
    public IEnumerable<IAppUser> GetAllAsync()
    {
      var users = appUserService.GetAllUsers().ToList();
      return users;
    }
  }
}
