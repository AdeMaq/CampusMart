using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
namespace Domain.DTOs
{
    
        public class ListingDTO
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
            public string Category { get; set; }
            public int Quantity { get; set; }
            public DateTime CreatedAt { get; set; }
            public string ImageUrl { get; set; }
            public string Status { get; set; }
            public int UserId { get; set; }
        }
    public class ListingCreateRequest
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public string Category { get; set; }

        public int Quantity { get; set; } = 1;

        public IFormFile? Image { get; set; }

        [Required]
        public int UserId { get; set; }
    }

}
