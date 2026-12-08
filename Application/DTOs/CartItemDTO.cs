using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CartItemDTO
    {
        public int Id { get; set; }
        public int ListingId { get; set; }
        public string ListingTitle { get; set; }     // Optional: helpful for UI
        public int Quantity { get; set; }
        public DateTime AddedAt { get; set; }
    }

}
