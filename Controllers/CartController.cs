using Microsoft.AspNetCore.Mvc;
using ShoppingApp.Models;
using ShoppingApp.Helpers;
using System.Collections.Generic;

namespace ShoppingApp.Controllers {
    public class CartController : Controller {
        public IActionResult Index() {
            var cart = HttpContext.Session.GetObject<List<Product>>("Cart") ?? new List<Product>();
            return View(cart);
        }

        public IActionResult Add(int id) {
            var cart = HttpContext.Session.GetObject<List<Product>>("Cart") ?? new List<Product>();
            var product = new Product { Id = id, Name = "Sample", Price = 100 };
            cart.Add(product);
            HttpContext.Session.SetObject("Cart", cart);
            return RedirectToAction("Index");
        }

        public IActionResult Checkout() {
            HttpContext.Session.Clear();
            return View();
        }
    }
}