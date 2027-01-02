using Microsoft.EntityFrameworkCore;
using PåPindenSocialPlatform.Data;
using PåPindenSocialPlatform.Interface;
using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public class FollowRepo : IFollowRepo
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public FollowRepo(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task AddAsync(Follow follow)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            context.Follows.Add(follow);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Follow follow)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            context.Follows.Remove(follow);
            await context.SaveChangesAsync();
        }

        public async Task<Follow?> GetAsync(string followerId, string followingId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Follows
                .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);
        }

        public async Task<List<string>> GetFollowingIdsAsync(string userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Follows
                .Where(f => f.FollowerId == userId)
                .Select(f => f.FollowingId)
                .ToListAsync();
        }

        public async Task<List<string>> GetFollowerIdsAsync(string userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Follows
                .Where(f => f.FollowingId == userId)
                .Select(f => f.FollowerId)
                .ToListAsync();
        }

        public async Task<int> CountFollowersAsync(string userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Follows.CountAsync(f => f.FollowingId == userId);
        }

        public async Task<int> CountFollowingAsync(string userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Follows.CountAsync(f => f.FollowerId == userId);
        }
    }
}