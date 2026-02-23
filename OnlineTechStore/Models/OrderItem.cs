using System.ComponentModel.DataAnnotations;

namespace OnlineTechStore.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }
        public Order Order { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше 0")]
        public decimal PriceAtPurchase { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть минимум 1")]
        public int Quantity { get; set; }
    }
}
