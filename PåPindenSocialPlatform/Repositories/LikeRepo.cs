using Microsoft.EntityFrameworkCore;
using PåPindenSocialPlatform.Data;
using PåPindenSocialPlatform.Interface;
using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public class LikeRepo : ILikeRepo
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public LikeRepo(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task AddAsync(Like like)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            context.Likes.Add(like);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Like like)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            context.Likes.Remove(like);
            await context.SaveChangesAsync();
        }

        public async Task<Like?> GetAsync(string userId, Guid postId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Likes
                .FirstOrDefaultAsync(l => l.UserId == userId && l.PostId == postId);
        }

        public async Task<int> CountByPostAsync(Guid postId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Likes.CountAsync(l => l.PostId == postId);
        }
    }
}