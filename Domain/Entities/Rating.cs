using Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Rating
    {
        [Key]
        public int Id { get; set; }

        [Range(1, 5)]
        public int Score { get; set; }

        [MaxLength(500)]
        public string Comment { get; set; }

        [Required]
        public DateTime RatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public int RaterId { get; set; }

        [Required]
        public int RateeId { get; set; }

        [ForeignKey("RaterId")]
        public User Rater { get; set; }

        [ForeignKey("RateeId")]
        public User Ratee { get; set; }
    }
}
