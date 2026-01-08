using Microsoft.AspNetCore.Mvc;
using OrderApi.OrderServices;
using Shared;

namespace OrderApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController(IOrderService orderService) : ControllerBase
    {
        [HttpGet("start-consuming-service")]
        public async Task<IActionResult> StartService()
        {
            await orderService.StartConsumingService();
            return NoContent();
        }

        [HttpGet("get-products")]
        public IActionResult GetProducts()
        {
            var products = orderService.GetProducts();
            return Ok(products);
        }

        [HttpPost("add-order")]
        public IActionResult AddOrder(Order order)
        {
            orderService.AddOrder(order);
            return Ok("Order is added");
        }

        [HttpGet("order-summary")]
        public IActionResult GetOrderSummary()
        {
            var sum = orderService.GetOrderSummary();
            return Ok(sum);
        }
    }
}