using Microsoft.AspNetCore.Mvc;
using MiniEcommerce.Data;
using MiniEcommerce.Models;



namespace MiniECommerce.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CartController(ApplicationDbContext db) { _db = db; }

        public IActionResult Index()
        {
            List<CartItem> cart = HttpContext.Session.GetObject<List<CartItem>>("cart") ?? new();
            return View(cart);
        }

        [HttpPost]
        public IActionResult AddToCart(int id, int qty)
        {
            var product = _db.Products.Find(id);
            if (product == null) return NotFound();

            List<CartItem> cart = HttpContext.Session.GetObject<List<CartItem>>("cart") ?? new();

            var item = cart.FirstOrDefault(x => x.ProductId == id);
            if (item != null)
                item.Quantity += qty;
            else
                cart.Add(new CartItem
                {
                    ProductId = id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = qty
                });

            HttpContext.Session.SetObject("cart", cart);
            return RedirectToAction("Index", "Product");
        }

        [HttpPost]
        public IActionResult Remove(int id)
        {
            List<CartItem> cart = HttpContext.Session.GetObject<List<CartItem>>("cart") ?? new();
            var item = cart.FirstOrDefault(x => x.ProductId == id);
            if (item != null)
                cart.Remove(item);

            HttpContext.Session.SetObject("cart", cart);
            return RedirectToAction("Index");
        }
    }
}
