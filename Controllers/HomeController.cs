using Microsoft.AspNetCore.Mvc;
using ShoppingApp.Models;
using System.Collections.Generic;

namespace ShoppingApp.Controllers {
    public class HomeController : Controller {
        public IActionResult Index() {
            var products = new List<Product> {
                new Product { Id = 1, Name = "Laptop", Price = 999 },
                new Product { Id = 2, Name = "Phone", Price = 499 }
            };
            return View(products);
        }
    }
}