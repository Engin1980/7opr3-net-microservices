using OrderBOService.Model;

namespace OrderBOService.Services
{
  public class OrderService
  {
    // store list of orders in memory for simplicity
    private readonly List<Order> orders = [];

    // constructor to initialize with some sample data
    public OrderService()
    {
      orders.Add(new Order { Id = 1, Amount = 123 });
      orders.Add(new Order { Id = 2, Amount = 456 });
      orders.Add(new Order { Id = 3, Amount = 789 });
    }

    public List<Order> GetOrders()
    {
      return [.. orders];
    }
  }
}
