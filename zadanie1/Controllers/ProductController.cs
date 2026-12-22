using Microsoft.AspNetCore.Mvc;
using zadanie1.Models;

namespace zadanie1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private static List<Product> products = new()
        {
            new Product { Id = 1, Name = "Мышь", Price = 1500 },
            new Product { Id = 2, Name = "Клавиатура", Price = 3000 },
            new Product { Id = 3, Name = "Монитор", Price = 15000 }
        };


        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost]
        public IActionResult Add(Product product)
        {
            product.Id = products.Max(p => p.Id) + 1;
            products.Add(product);
            return Ok(product);
        }
    }
}
