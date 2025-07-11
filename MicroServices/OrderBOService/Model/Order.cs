using Interfaces;

namespace OrderBOService.Model
{
  public class Order : IOrder
  {
    public int Id { get; internal set; }
    public double Amount { get; internal set; }
  }
}
