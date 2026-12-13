using System.ComponentModel.DataAnnotations;

namespace RestaranQueue.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название товара")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Название должно содержать от 2 до 100 символов")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500,
            ErrorMessage = "Описание не должно превышать 500 символов")]
        public string? Description { get; set; }

        [Range(1, 100000,
            ErrorMessage = "Цена должна быть больше нуля")]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}
