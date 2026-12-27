using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public interface ILikeRepo
    {
        Task AddAsync(Like like);
        Task DeleteAsync(Like like);
        Task<Like?> GetAsync(string userId, Guid postId);
        Task<int> CountByPostAsync(Guid postId);
    }
}