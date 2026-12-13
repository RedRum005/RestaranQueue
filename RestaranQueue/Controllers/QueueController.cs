using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaranQueue.Data;

namespace RestaranQueue.Controllers
{
    public class QueueController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QueueController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Where(order => order.Status != "Выдан")
                .OrderBy(order => order.CreatedAt)
                .ToListAsync();

            return View(orders);
        }
    }
}
