using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ICartService
    {
        Task<CartDto> GetUserCartAsync(int userId);
        Task AddToCartAsync(int userId, int listingId, int quantity);
        Task RemoveFromCartAsync(int userId, int cartItemId);
        Task UpdateCartItemAsync(int userId, int cartItemId, int quantity);
        Task CheckoutCartAsync(int userId);
    }

}
