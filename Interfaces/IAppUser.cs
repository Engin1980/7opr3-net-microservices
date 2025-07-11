using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
  public interface IAppUser
  {
    int Id { get; }
    string Email { get; }
    string PasswordHash { get; }
  }
}
