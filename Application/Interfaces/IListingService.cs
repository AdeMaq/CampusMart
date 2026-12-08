using Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IListingService
    {
        Task<ListingDTO> GetByIdAsync(int id);
        Task<IEnumerable<ListingDTO>> GetAllAsync();
        Task<IEnumerable<ListingDTO>> GetByUserIdAsync(int userId);
        Task AddAsync(ListingDTO listingDto);
        Task UpdateAsync(ListingDTO listingDto);
        Task DeleteAsync(int id);
    }
}
