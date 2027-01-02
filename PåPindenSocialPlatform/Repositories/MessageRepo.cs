using Microsoft.EntityFrameworkCore;
using PåPindenSocialPlatform.Data;
using PåPindenSocialPlatform.Interface;
using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public class MessageRepo : IMessageRepo
    {
        private const int PageSize = 20;

        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public MessageRepo(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task AddAsync(Message message)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            context.Messages.Add(message);
            await context.SaveChangesAsync();
        }

        public async Task<List<Message>> GetConversationAsync(string userId, string otherUserId, int page)
        {
            if (page < 1) page = 1;

            using var context = await _contextFactory.CreateDbContextAsync();

            var messages = await context.Messages
                .Where(m => (m.SenderId == userId && m.ReceiverId == otherUserId)
                         || (m.SenderId == otherUserId && m.ReceiverId == userId))
                .OrderByDescending(m => m.DateOfMessage)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            messages.Reverse();   // the page is shown oldest to newest, like a chat
            return messages;
        }

        public async Task<List<Message>> GetLatestPerChatAsync(string userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var latest = await context.Messages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .GroupBy(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                .Select(g => g.OrderByDescending(m => m.DateOfMessage).First())
                .ToListAsync();

            return latest.OrderByDescending(m => m.DateOfMessage).ToList();
        }

        public async Task<List<Message>> GetUnreadAsync(string receiverId, string senderId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Messages
                .Where(m => m.ReceiverId == receiverId && m.SenderId == senderId && !m.IsRead)
                .ToListAsync();
        }

        public async Task UpdateAsync(Message message)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            context.Messages.Update(message);
            await context.SaveChangesAsync();
        }
    }
}