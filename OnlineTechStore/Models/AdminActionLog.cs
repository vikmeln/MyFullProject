using System.ComponentModel.DataAnnotations;

namespace OnlineTechStore.Models
{
    public class AdminActionLog
    {
        public int Id { get; set; }
        [Required]
        public string AdminUserId { get; set; }
        [Required]
        [MaxLength(100)]
        public string Action { get; set; }
        [MaxLength(100)]
        public string EntityName { get; set; }

        public int? EntityId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string Details { get; set; }
    }
}
