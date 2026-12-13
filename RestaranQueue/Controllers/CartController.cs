using Microsoft.AspNetCore.Mvc;
using RestaranQueue.Extensions;
using RestaranQueue.Models;

namespace RestaranQueue.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            return View(cart);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            if (quantity < 1 || quantity > 99)
            {
                return BadRequest("Количество должно быть от 1 до 99.");
            }

            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item == null)
            {
                return NotFound();
            }

            item.Quantity = quantity;

            HttpContext.Session.SetObject("Cart", cart);

            return RedirectToAction(nameof(Index));
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                cart.Remove(item);
            }

            HttpContext.Session.SetObject("Cart", cart);

            return RedirectToAction(nameof(Index));
        }

    }

}
