using OnlineTechStore.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineTechStore.DTOs.Order
{
    public class ChangeOrderStatusDto
    {
        [Required]
        public OrderStatus Status { get; set; }
    }
}
