using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public interface ICommentRepo
    {
        Task AddAsync(Comment comment);
        Task<Comment?> GetByIdAsync(Guid commentId);
        Task<List<Comment>> GetByPostAsync(Guid postId, int page);
        Task DeleteAsync(Comment comment);
    }
}