using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OnlineStoreMVC.Infrastructure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChartsController : ControllerBase
    {
        private readonly OnlineStoreDbContext _context;

        public ChartsController(OnlineStoreDbContext context)
        {
            _context = context;
        }

        public record ProductsByCategoryResponseItem(string CategoryName, int ProductCount);
        public record ProductPriceResponseItem(string ProductName, decimal Price);

        [HttpGet("productsByCategory")]
        public async Task<JsonResult> GetProductsByCategoryAsync(CancellationToken cancellationToken)
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync(cancellationToken);

            var data = products
                .GroupBy(p => p.Category?.Name ?? "Без категорії")
                .Select(g => new ProductsByCategoryResponseItem(g.Key, g.Count()))
                .OrderBy(x => x.CategoryName)
                .ToList();

            return new JsonResult(data);
        }

        [HttpGet("productPrices")]
        public async Task<JsonResult> GetProductPricesAsync(CancellationToken cancellationToken)
        {
            var products = await _context.Products
                .ToListAsync(cancellationToken);

            var data = products
                .Select(p => new ProductPriceResponseItem(p.Name, p.Price))
                .OrderBy(p => p.ProductName)
                .ToList();

            return new JsonResult(data);
        }
    }
}
