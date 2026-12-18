using authUserApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace authUserApi.Controllers
{
    [Route("products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AuthuserContext _context;

        public ProductsController(AuthuserContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            try
            {
                var products = await _context.Products
                    .OrderBy(p => p.Name)
                    .Select(p => new { p.Id, p.Name, p.Price, p.Image })
                    .ToListAsync();

                return StatusCode(200, new { message = "Termékek", result = products });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Szerver oldali hiba" });
            }
        }
    }
}
