using Domain.Entities;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repositories
{
    public class ListingRepository
    {
        private readonly MartContext _context;

        public ListingRepository(MartContext context)
        {
            _context = context;
        }

        public async Task<Listing> GetByIdAsync(int id)
        {
            return await _context.Listings.FindAsync(id);
        }

        public async Task<IEnumerable<Listing>> GetAllAsync()
        {
            return await _context.Listings.ToListAsync();
        }

        public async Task<IEnumerable<Listing>> GetByUserIdAsync(int userId)
        {
            return await _context.Listings.Where(x => x.UserId == userId).ToListAsync();
        }

        public async Task AddAsync(Listing listing)
        {
            await _context.Listings.AddAsync(listing);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Listing listing)
        {
            _context.Listings.Update(listing);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var listing = await _context.Listings.FindAsync(id);
            if (listing != null)
            {
                _context.Listings.Remove(listing);
                await _context.SaveChangesAsync();
            }
        }
    }
}
