using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class Favorite
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ListingId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("ListingId")]
        public Listing Listing { get; set; }
    }
}
