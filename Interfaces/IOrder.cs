using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
  public interface IOrder
  {
    int Id { get; }
    double Amount { get; }
  }
}
