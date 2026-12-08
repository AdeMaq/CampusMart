using Domain.DTOs;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ListingsController : ControllerBase
    {
        private readonly IListingService _service;

        public ListingsController(IListingService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var listing = await _service.GetByIdAsync(id);
            if (listing == null) return NotFound();
            return Ok(listing);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var listings = await _service.GetAllAsync();
            return Ok(listings);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var listings = await _service.GetByUserIdAsync(userId);
            return Ok(listings);
        }

        [HttpPost]
        [HttpPost]
        [RequestSizeLimit(10_000_000)] // optional: limit file size to 10MB
        public async Task<IActionResult> Create([FromForm] ListingCreateRequest request)
        {
            string imageUrl = null;

            if (request.Image != null && request.Image.Length > 0)
            {
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(request.Image.FileName)}";
                var filePath = Path.Combine("wwwroot/images", fileName);

                // Ensure the folder exists
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await request.Image.CopyToAsync(stream);
                }

                imageUrl = $"/images/{fileName}";
            }

            var dto = new ListingDTO
            {
                Title = request.Title,
                Description = request.Description,
                Price = request.Price,
                Category = request.Category,
                Quantity = request.Quantity,
                CreatedAt = DateTime.UtcNow,
                ImageUrl = imageUrl,
                Status = "Available",
                UserId = request.UserId
            };

            await _service.AddAsync(dto);
            return Ok();
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ListingDTO listingDto)
        {
            if (id != listingDto.Id) return BadRequest("ID mismatch");
            await _service.UpdateAsync(listingDto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }
    }

}
