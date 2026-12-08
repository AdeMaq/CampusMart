using Domain.DTOs;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Repositories;
using Application.Interfaces;
namespace Application.Services
{
    public class ListingService : IListingService
    {
        private readonly ListingRepository _repository;

        public ListingService(ListingRepository repository)
        {
            _repository = repository;
        }

        public async Task<ListingDTO> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return null;

            return MapToDto(entity);
        }

        public async Task<IEnumerable<ListingDTO>> GetAllAsync()
        {
            var listings = await _repository.GetAllAsync();
            return listings.Select(MapToDto);
        }

        public async Task<IEnumerable<ListingDTO>> GetByUserIdAsync(int userId)
        {
            var listings = await _repository.GetByUserIdAsync(userId);
            return listings.Select(MapToDto);
        }

        public async Task AddAsync(ListingDTO dto)
        {
            var entity = new Listing
            {
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                Category = dto.Category,
                Quantity = dto.Quantity,
                CreatedAt = dto.CreatedAt,
                ImageUrl = dto.ImageUrl,
                Status = dto.Status,
                UserId = dto.UserId
            };

            await _repository.AddAsync(entity);
        }

        public async Task UpdateAsync(ListingDTO dto)
        {
            var entity = new Listing
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                Category = dto.Category,
                Quantity = dto.Quantity,
                CreatedAt = dto.CreatedAt,
                ImageUrl = dto.ImageUrl,
                Status = dto.Status,
                UserId = dto.UserId
            };

            await _repository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        private ListingDTO MapToDto(Listing listing) => new ListingDTO
        {
            Id = listing.Id,
            Title = listing.Title,
            Description = listing.Description,
            Price = listing.Price,
            Category = listing.Category,
            Quantity = listing.Quantity,
            CreatedAt = listing.CreatedAt,
            ImageUrl = listing.ImageUrl,
            Status = listing.Status,
            UserId = listing.UserId
        };
    }

}
