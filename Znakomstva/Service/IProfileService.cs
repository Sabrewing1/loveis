// Services/IProfileService.cs
using Microsoft.EntityFrameworkCore;

public interface IProfileService
{
    Task<List<UserProfile>> GetProfilesAsync();
    Task<UserProfile> GetProfileAsync(int id);
    Task<UserProfile> GetProfileByUserIdAsync(string userId);
    Task CreateProfileAsync(UserProfile profile);
    Task UpdateProfileAsync(UserProfile profile);
    Task<List<UserProfile>> SearchProfilesAsync(string searchTerm, List<int> interestIds);
}

// Services/ProfileService.cs
public class ProfileService : IProfileService
{
    private readonly ApplicationDbContext _context;

    public ProfileService(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task CreateProfileAsync(UserProfile profile)
    {
        throw new NotImplementedException();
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
            .Include(p => p.UserInterests)
            .ThenInclude(ui => ui.Interest)
            .FirstOrDefaultAsync(p => p.UserId == userId);
    }

    public async Task UpdateProfileAsync(UserProfile profile)
    {
        _context.UserProfiles.Update(profile);
        await _context.SaveChangesAsync();
    }




    public async Task<List<UserProfile>> GetProfilesAsync()
    {
        return await _context.UserProfiles
            .Include(p => p.UserInterests)
            .ThenInclude(ui => ui.Interest)
            .ToListAsync();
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



    // Services/IMessageService.cs
    public interface IMessageService
    {
        Task<List<Message>> GetConversationAsync(string user1Id, string user2Id);
        Task SendMessageAsync(Message message);
        Task MarkAsReadAsync(int messageId);
    }

    // Services/MessageService.cs
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext _context;

        public MessageService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Message>> GetConversationAsync(string user1Id, string user2Id)
        {
            return await _context.Messages
                .Where(m => (m.SenderId == user1Id && m.ReceiverId == user2Id) ||
                           (m.SenderId == user2Id && m.ReceiverId == user1Id))
                .OrderBy(m => m.SentAt)
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .ToListAsync();
        }

        public Task MarkAsReadAsync(int messageId)
        {
            throw new NotImplementedException();
        }

        public Task SendMessageAsync(Message message)
        {
            throw new NotImplementedException();
        }
    }
}
