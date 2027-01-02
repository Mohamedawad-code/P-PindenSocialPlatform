using Microsoft.EntityFrameworkCore;
using PåPindenSocialPlatform.Data;
using PåPindenSocialPlatform.Interface;
using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public class CommentRepo : ICommentRepo
    {
        private const int PageSize = 20;

        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public CommentRepo(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task AddAsync(Comment comment)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            context.Comments.Add(comment);
            await context.SaveChangesAsync();
        }

        public async Task<Comment?> GetByIdAsync(Guid commentId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Comments
                .FirstOrDefaultAsync(c => c.CommentId == commentId);
        }

        public async Task<List<Comment>> GetByPostAsync(Guid postId, int page)
        {
            if (page < 1) page = 1;

            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Comments
                .Where(c => c.PostId == postId)
                .OrderBy(c => c.DateOfComment)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task DeleteAsync(Comment comment)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            context.Comments.Remove(comment);
            await context.SaveChangesAsync();
        }
    }
}