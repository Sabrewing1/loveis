using Microsoft.EntityFrameworkCore;
using Znakomstva.Data;
using Znakomstva.Data.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Znakomstva.Services
{
    public class ProfileService : IProfileService
    {
        private readonly ApplicationDbContext _context;

        public ProfileService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserProfile>> GetProfilesAsync()
        {
            return await _context.UserProfiles
                .Include(p => p.UserInterests)
                .ThenInclude(ui => ui.Interest)
                .ToListAsync();
        }

        public async Task<UserProfile> GetProfileAsync(int id)
        {
            return await _context.UserProfiles
                .Include(p => p.UserInterests)
                .ThenInclude(ui => ui.Interest)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<UserProfile> GetProfileByUserIdAsync(string userId)
        {
            return await _context.UserProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task CreateProfileAsync(UserProfile profile)
        {
            _context.UserProfiles.Add(profile);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateProfileAsync(UserProfile profile)
        {
            _context.UserProfiles.Update(profile);
            await _context.SaveChangesAsync();
        }

        public async Task<List<UserProfile>> SearchProfilesAsync(string searchTerm, List<int> interestIds)
        {
            var query = _context.UserProfiles
                .Include(p => p.UserInterests)
                .ThenInclude(ui => ui.Interest)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(p =>
                    p.Name.Contains(searchTerm) ||
                    p.City.Contains(searchTerm) ||
                    p.Bio.Contains(searchTerm));
            }

            if (interestIds != null && interestIds.Any())
            {
                query = query.Where(p =>
                    p.UserInterests.Any(ui => interestIds.Contains(ui.InterestId)));
            }

            return await query.ToListAsync();
        }

        public async Task<List<Interest>> GetAllInterestsAsync()
        {
            return await _context.Interests.ToListAsync();
        }
    }
}
