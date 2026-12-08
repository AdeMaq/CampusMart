
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Domain.Entities
{
    public class User 
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [MaxLength]
        public string ProfilePictureUrl { get; set; }

        [Required]
        public bool IsVerified { get; set; } = false;

        [Required]
        public string Role { get; set; } = "User"; // "User" or "Admin"

        public ICollection<Listing> Listings { get; set; }
        public ICollection<ChatMessage> SentMessages { get; set; }
        public ICollection<ChatMessage> ReceivedMessages { get; set; }
        public ICollection<Favorite> Favorites { get; set; }
        public ICollection<Rating> RatingsGiven { get; set; }
        public ICollection<Rating> RatingsReceived { get; set; }
        public ICollection<Follow> Followers { get; set; }
        public ICollection<Follow> Following { get; set; }
        public Cart Cart { get; set; }
        public ICollection<Notification> Notifications { get; set; }
    }
}
