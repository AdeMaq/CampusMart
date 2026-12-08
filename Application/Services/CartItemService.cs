using Application.DTOs;
using Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Domain.Interfaces;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Application.Interfaces;
namespace Application.Services
{
    public class CartItemService : ICartItemService
    {
        private readonly CartItemRepository _cartItemRepository;

        public CartItemService(CartItemRepository cartItemRepository)
        {
            _cartItemRepository = cartItemRepository;
        }

        public async Task<CartItemDTO> GetCartItemByIdAsync(int id)
        {
            var item = await _cartItemRepository.GetCartItemByIdAsync(id);
            if (item == null) return null;

            return new CartItemDTO
            {
                Id = item.Id,
                ListingId = item.ListingId,
                ListingTitle = item.Listing?.Title ?? "Unknown",
                Quantity = item.Quantity,
                AddedAt = item.AddedAt
            };
        }

        public async Task<IEnumerable<CartItemDTO>> GetCartItemsByCartIdAsync(int cartId)
        {
            var items = await _cartItemRepository.GetCartItemsByCartIdAsync(cartId);
            return items.Select(item => new CartItemDTO
            {
                Id = item.Id,
                ListingId = item.ListingId,
                ListingTitle = item.Listing?.Title ?? "Unknown",
                Quantity = item.Quantity,
                AddedAt = item.AddedAt
            });
        }

        public async Task AddAsync(CartItemDTO itemDto)
        {
            var entity = new CartItem
            {
                ListingId = itemDto.ListingId,
                Quantity = itemDto.Quantity,
                AddedAt = itemDto.AddedAt
                // CartId must be set externally before calling this if needed
            };

            await _cartItemRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(CartItemDTO itemDto)
        {
            var entity = new CartItem
            {
                Id = itemDto.Id,
                ListingId = itemDto.ListingId,
                Quantity = itemDto.Quantity,
                AddedAt = itemDto.AddedAt
                // CartId is not updated here since DTO doesn't include it
            };

            await _cartItemRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _cartItemRepository.DeleteAsync(id);
        }
    }
}
