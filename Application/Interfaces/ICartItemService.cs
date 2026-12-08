using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ICartItemService
    {
        Task<CartItemDTO> GetCartItemByIdAsync(int id);
        Task<IEnumerable<CartItemDTO>> GetCartItemsByCartIdAsync(int cartId);
        Task AddAsync(CartItemDTO itemDto);
        Task UpdateAsync(CartItemDTO itemDto);
        Task DeleteAsync(int id);
    }

}
