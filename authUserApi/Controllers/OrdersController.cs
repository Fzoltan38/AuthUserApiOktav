using authUserApi.Models;
using authUserApi.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace authUserApi.Controllers
{
    [Route("orders")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly AuthuserContext _context;

        public OrdersController(AuthuserContext context)
        {
            _context = context;
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders()
        {
            try
            {
                return StatusCode(200, new { message = "Rendeléseim", result = await GetOrderList(OwnId()) });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Szerver oldali hiba" });
            }
        }

        [HttpGet]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetOrders()
        {
            try
            {
                return StatusCode(200, new { message = "Rendelések", result = await GetOrderList(null) });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Szerver oldali hiba" });
            }
        }

        [HttpPost("newOrder")]
        public async Task<IActionResult> NewOrder([FromBody] NewOrderDto newOrderDto)
        {
            try
            {
                var userId = OwnId();

                if (newOrderDto.UserId is not null && newOrderDto.UserId != userId)
                {
                    if (!User.IsInRole("admin"))
                    {
                        return StatusCode(403, new { message = "Más nevében csak admin rendelhet" });
                    }

                    userId = newOrderDto.UserId.Value;
                }

                if (!await _context.Users.AnyAsync(u => u.Id == userId))
                {
                    return StatusCode(404, new { message = "Nincs ilyen user" });
                }

                var order = new Order
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    OrderTime = DateTime.Now
                };

                foreach (var item in newOrderDto.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);

                    if (product is null)
                    {
                        return StatusCode(404, new { message = "Nincs ilyen termék" });
                    }

                    if (order.OrderItems.Any(i => i.ProductId == item.ProductId && i.Size == item.Size))
                    {
                        return StatusCode(400, new { message = "Egy termék egy méretben csak egyszer szerepelhet" });
                    }

                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = product.Id,
                        Size = item.Size,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price
                    });
                }

                await _context.Orders.AddAsync(order);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Rendelés rögzítve", result = order.Id });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Szerver oldali hiba" });
            }
        }

        private Guid OwnId()
        {
            return Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        private async Task<object> GetOrderList(Guid? userId)
        {
            return await _context.Orders
                .Where(o => userId == null || o.UserId == userId)
                .OrderByDescending(o => o.OrderTime)
                .Select(o => new
                {
                    o.Id,
                    o.OrderTime,
                    UserName = o.User.Name,
                    Items = o.OrderItems.Select(i => new
                    {
                        ProductName = i.Product.Name,
                        i.Size,
                        i.Quantity,
                        i.UnitPrice
                    }).ToList()
                })
                .ToListAsync();
        }
    }
}
