using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class Listing
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; }

        [Required, MaxLength(500)]
        public string Description { get; set; }

        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Required, MaxLength(50)]
        public string Category { get; set; }

        [Required]

        public int Quantity { get; set; } = 1;  // New quantity field

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [MaxLength]
        public string ImageUrl { get; set; }

        [Required, MaxLength(20)]
        public string Status { get; set; } = "Available"; // "Available", "Reserved", "Sold"

        // Foreign Key
        [Required]
        public int UserId { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public User User { get; set; }
        public ICollection<ChatMessage> Messages { get; set; }
        public ICollection<Favorite> Favorites { get; set; }
        public ICollection<CartItem> CartItems { get; set; }
    }

}
