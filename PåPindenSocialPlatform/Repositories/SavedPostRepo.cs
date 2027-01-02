using Microsoft.EntityFrameworkCore;
using PåPindenSocialPlatform.Data;
using PåPindenSocialPlatform.Interface;
using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public class SavedPostRepo : ISavedPostRepo
    {
        private const int PageSize = 20;

        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public SavedPostRepo(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task AddAsync(SavedPost saved)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            context.SavedPosts.Add(saved);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(SavedPost saved)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            context.SavedPosts.Remove(saved);
            await context.SaveChangesAsync();
        }

        public async Task<SavedPost?> GetAsync(string userId, Guid postId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.SavedPosts
                .FirstOrDefaultAsync(s => s.UserId == userId && s.PostId == postId);
        }

        public async Task<List<Post>> GetSavedPostsAsync(string userId, int page)
        {
            if (page < 1) page = 1;

            using var context = await _contextFactory.CreateDbContextAsync();

            var savedPosts = await context.SavedPosts
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.DateOfSave)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .Include(s => s.Post)
                    .ThenInclude(p => p.Author)
                .ToListAsync();

            return savedPosts.Select(s => s.Post).ToList();
        }
    }
}