using Ecommerce.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Web.Controllers
{
    public class ProductController : Controller
    {
        static List<ProductVM> products = new List<ProductVM>()
        {
            new ProductVM { Id = 1, Name = "Laptop", Price = 999.99, Stock = 10 },
            new ProductVM { Id = 2, Name = "Smartphone", Price = 499.99, Stock = 20 },
            new ProductVM { Id = 3, Name = "Headphones", Price = 199.99, Stock = 15 }
        };

        public IActionResult Index()
        {
            return View(products);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductVM product)
        {
            if (product == null)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                // Return the same view so validation messages are shown.
                return View(product);
            }

            var nextId = products.Any() ? products.Max(p => p.Id) + 1 : 1;
            product.Id = nextId;
            products.Add(product);

            return RedirectToAction(nameof(Index));
        }
    }
}