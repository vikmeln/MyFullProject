using System.ComponentModel.DataAnnotations;

namespace OnlineTechStore.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public OrderStatus Status { get; set; } = OrderStatus.Created;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal TotalPrice { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<OrderItem> OrderItems { get; set; }
    }

    public enum OrderStatus
    {
        Created,     // заказ создан
        Paid,        // оплачен
        Shipped,     // отправлен
        Completed,   // завершён
        Cancelled    // отменён
    }
}
