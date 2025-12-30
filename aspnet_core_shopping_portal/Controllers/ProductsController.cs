using aspnet_core_shopping_portal.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace aspnet_core_shopping_portal.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 999.99m, Description = "High performance laptop" },
                new Product { Id = 2, Name = "Smartphone", Price = 499.99m, Description = "Latest smartphone" },
                new Product { Id = 3, Name = "Headphones", Price = 199.99m, Description = "Noise cancelling headphones" },
                new Product { Id = 4, Name = "Monitor", Price = 299.99m, Description = "4K Ultra HD Monitor" }
            };

            return View(products);
        }
    }
}
