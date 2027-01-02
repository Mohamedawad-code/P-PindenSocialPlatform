using Microsoft.EntityFrameworkCore;
using PåPindenSocialPlatform.Data;
using PåPindenSocialPlatform.Interface;
using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public class ShareRepo : IShareRepo
    {
        private const int PageSize = 20;

        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public ShareRepo(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task AddAsync(Share share)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            context.Shares.Add(share);
            await context.SaveChangesAsync();
        }

        public async Task<List<Share>> GetByReceiverAsync(string userId, int page)
        {
            if (page < 1) page = 1;

            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Shares
                .Where(s => s.ReceiverId == userId)
                .OrderByDescending(s => s.DateOfShare)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .Include(s => s.Post)
                    .ThenInclude(p => p.Author)
                .ToListAsync();
        }
    }
}