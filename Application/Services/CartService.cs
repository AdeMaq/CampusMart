using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    using Application.DTOs;
    using Domain.Interfaces;
    using Domain.Entities;
    using Infrastructure.Repositories;
    using Application.Interfaces;
    public class CartService : ICartService
    {
        private readonly CartRepository _cartRepository;

        public CartService(CartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task<CartDto> GetUserCartAsync(int userId)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null) return null;

            return new CartDto
            {
                Id = cart.Id,
                UserId = cart.UserId,
                Items = cart.Items.Select(i => new CartItemDTO
                {
                    Id = i.Id,
                    ListingId = i.ListingId,
                    ListingTitle = i.Listing?.Title ?? "Unknown",
                    Quantity = i.Quantity,
                    AddedAt = i.AddedAt
                }).ToList()
            };
        }

        public async Task AddToCartAsync(int userId, int listingId, int quantity)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
            {
                cart = new Cart { UserId = userId, Items = new List<CartItem>() };
                _cartRepository.CreateEmptyCart(cart); // You should add this method in repo
            }

            await _cartRepository.AddItemToCartAsync(cart.Id, listingId, quantity);
        }

        public async Task RemoveFromCartAsync(int userId, int cartItemId)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null || !cart.Items.Any(i => i.Id == cartItemId))
                throw new UnauthorizedAccessException("Item not found in user's cart.");

            await _cartRepository.RemoveItemFromCartAsync(cartItemId);
        }

        public async Task UpdateCartItemAsync(int userId, int cartItemId, int quantity)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null || !cart.Items.Any(i => i.Id == cartItemId))
                throw new UnauthorizedAccessException("Item not found in user's cart.");

            await _cartRepository.UpdateCartItemQuantityAsync(cartItemId, quantity);
        }

        public async Task CheckoutCartAsync(int userId)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null || !cart.Items.Any())
                throw new InvalidOperationException("Cart is empty.");

            await _cartRepository.ClearCartAsync(cart.Id);
        }
    }
}
