using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public interface IPostRepo
    {
        Task AddAsync(Post post);
        Task<Post?> GetByIdAsync(Guid postId);
        Task<List<Post>> GetByUserAsync(string userId);
        Task<List<Post>> GetByUsersAsync(List<string> userIds, int page);
        Task<List<Post>> GetLatestAsync(int page);
        Task DeleteAsync(Post post);
    }
}