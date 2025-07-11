using Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderBOService.Services;

namespace OrderBOService.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize]
  public class OrderController(OrderService orderService)
  {
    [HttpGet]
    public ActionResult<List<IOrder>> GetOrders()
    {
      var orders = orderService.GetOrders()
        .Cast<IOrder>()
        .ToList();
      return orders;
    }
  }
}
