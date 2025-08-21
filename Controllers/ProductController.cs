using BlogDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlogDemo.Controllers
{
    public class ProductController : Controller
    {
        //Sample Data
        private static readonly List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Tablet", Slug = "tablet", Description = "A lightweight tablet for work, study, and entertainment.", Price = 40000.00m, CreatedAt = DateTime.Now },
            new Product { Id = 2, Name = "Bluetooth Speaker", Slug = "bluetooth-speaker", Description = "Portable Bluetooth speaker with deep bass and long battery life.", Price = 15000.00m, CreatedAt = DateTime.Now },
            new Product { Id = 3, Name = "Gaming Console", Slug = "gaming-console", Description = "Next-gen gaming console with ultra-fast load times and 4K support.", Price = 50000.00m, CreatedAt = DateTime.Now },
            new Product { Id = 4, Name = "Wireless Earbuds", Slug = "wireless-earbuds", Description = "Compact wireless earbuds with noise cancellation and clear sound.", Price = 18000.00m, CreatedAt = DateTime.Now }
        };
        //Action method to return the list of products
        [Route("products/{slug}")]
        public IActionResult Detail(string slug)
        {
            // Find the first product whose Slug matches the given slug
            var product = products.FirstOrDefault(p => p.Slug == slug);

            // If no product is found, return a 404 Not Found response
            if (product == null)
            {
                return NotFound();
            }
            // If product is found, send it to the corresponding View
            return View(product);
        }
    }
}