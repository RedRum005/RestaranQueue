using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaranQueue.Data;
using RestaranQueue.Extensions;
using RestaranQueue.Models;

namespace RestaranQueue.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(order => order.Items)
                .OrderByDescending(order => order.CreatedAt)
                .ToListAsync();

            return View(orders);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create()
        {
            var cart = HttpContext.Session
                .GetObject<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            if (!cart.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            if (cart.Any(item =>
                item.Quantity < 1 ||
                item.Quantity > 99))
            {
                return BadRequest("Некорректное количество товара.");
            }

            var productIds = cart
                .Select(item => item.ProductId)
                .Distinct()
                .ToList();

            var products = await _context.Products
                .Where(product =>
                    productIds.Contains(product.Id) &&
                    product.IsAvailable)
                .ToDictionaryAsync(product => product.Id);

            if (products.Count != productIds.Count)
            {
                return BadRequest(
                    "Некоторые товары больше недоступны."
                );
            }

            var order = new Order();

            foreach (var item in cart)
            {
                var product = products[item.ProductId];

                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = item.Quantity
                });
            }

            order.TotalPrice = order.Items.Sum(
                item => item.Price * item.Quantity
            );

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Index", "Orders");
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var allowedStatuses = new[]
            {
        "Принят",
        "Готовится",
        "Готов",
        "Выдан"
    };

            if (!allowedStatuses.Contains(status))
            {
                return BadRequest();
            }

            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            order.Status = status;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


    }
}
