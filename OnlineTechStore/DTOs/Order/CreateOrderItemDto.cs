using System.ComponentModel.DataAnnotations;

namespace OnlineTechStore.DTOs.Order
{
    public class CreateOrderItemDto
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть минимум 1")]
        public int Quantity { get; set; }
    }
}
