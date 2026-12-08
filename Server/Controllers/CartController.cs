using Application.DTOs;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application.Interfaces;
using Application.Services;

namespace Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly ICartItemService _cartItemService;

        public CartController(ICartService cartService, ICartItemService cartItemService)
        {
            _cartService = cartService;
            _cartItemService = cartItemService;
        }

        // GET: api/cart/user/5
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetCartByUserId(int userId)
        {
            var cart = await _cartService.GetUserCartAsync(userId);
            if (cart == null) return NotFound();
            return Ok(cart);
        }

        // POST: api/cart/add
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart(int userId, int listingId, int quantity)
        {
            await _cartService.AddToCartAsync(userId, listingId, quantity);
            return Ok();
        }

        // PUT: api/cart/update
        [HttpPut("update")]
        public async Task<IActionResult> UpdateCartItem(int userId, int cartItemId, int quantity)
        {
            try
            {
                await _cartService.UpdateCartItemAsync(userId, cartItemId, quantity);
                return Ok();
            }
            catch (UnauthorizedAccessException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // DELETE: api/cart/remove
        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveFromCart(int userId, int cartItemId)
        {
            try
            {
                await _cartService.RemoveFromCartAsync(userId, cartItemId);
                return Ok();
            }
            catch (UnauthorizedAccessException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST: api/cart/checkout/5
        [HttpPost("checkout/{userId}")]
        public async Task<IActionResult> CheckoutCart(int userId)
        {
            try
            {
                await _cartService.CheckoutCartAsync(userId);
                return Ok("Cart checked out and cleared.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/cart/item/5
        [HttpGet("item/{id}")]
        public async Task<IActionResult> GetCartItemById(int id)
        {
            var item = await _cartItemService.GetCartItemByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // GET: api/cart/items/cart/3
        [HttpGet("items/cart/{cartId}")]
        public async Task<IActionResult> GetCartItemsByCartId(int cartId)
        {
            var items = await _cartItemService.GetCartItemsByCartIdAsync(cartId);
            return Ok(items);
        }

        // POST: api/cart/item
        [HttpPost("item")]
        public async Task<IActionResult> AddCartItem([FromBody] CartItemDTO itemDto)
        {
            await _cartItemService.AddAsync(itemDto);
            return Ok();
        }

        // PUT: api/cart/item
        [HttpPut("item")]
        public async Task<IActionResult> UpdateCartItem([FromBody] CartItemDTO itemDto)
        {
            await _cartItemService.UpdateAsync(itemDto);
            return Ok();
        }

        // DELETE: api/cart/item/5
        [HttpDelete("item/{id}")]
        public async Task<IActionResult> DeleteCartItem(int id)
        {
            await _cartItemService.DeleteAsync(id);
            return Ok();
        }
    }
}
