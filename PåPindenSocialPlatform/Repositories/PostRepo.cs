using Microsoft.EntityFrameworkCore;
using PåPindenSocialPlatform.Data;
using PåPindenSocialPlatform.Interface;
using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public class PostRepo : IPostRepo
    {
        private const int PageSize = 20;

        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public PostRepo(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task AddAsync(Post post)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            context.Posts.Add(post);
            await context.SaveChangesAsync();
        }

        public async Task<Post?> GetByIdAsync(Guid postId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Posts
                .Include(p => p.Author)
                .FirstOrDefaultAsync(p => p.PostId == postId);
        }

        public async Task<List<Post>> GetByUserAsync(string userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Posts
                .Include(p => p.Author)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.DateOfPost)
                .ToListAsync();
        }

        public async Task<List<Post>> GetByUsersAsync(List<string> userIds, int page)
        {
            if (page < 1) page = 1;

            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Posts
                .Include(p => p.Author)
                .Where(p => userIds.Contains(p.UserId))
                .OrderByDescending(p => p.DateOfPost)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<List<Post>> GetLatestAsync(int page)
        {
            if (page < 1) page = 1;

            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Posts
                .Include(p => p.Author)
                .OrderByDescending(p => p.DateOfPost)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task DeleteAsync(Post post)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            context.Posts.Remove(post);
            await context.SaveChangesAsync();
        }
    }
}