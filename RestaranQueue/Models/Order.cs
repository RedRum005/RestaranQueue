using System.ComponentModel.DataAnnotations;

namespace RestaranQueue.Models
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Принят";

        public decimal TotalPrice { get; set; }

        public List<OrderItem> Items { get; set; } = new();
    }
}
