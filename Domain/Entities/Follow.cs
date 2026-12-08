using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class Follow
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int FollowerId { get; set; }

        [Required]
        public int FollowedId { get; set; }

        [Required]
        public DateTime FollowedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("FollowerId")]
        public User Follower { get; set; }

        [ForeignKey("FollowedId")]
        public User Followed { get; set; }
    }
}
