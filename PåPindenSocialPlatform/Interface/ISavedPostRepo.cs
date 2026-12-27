using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public interface ISavedPostRepo
    {
        Task AddAsync(SavedPost saved);
        Task DeleteAsync(SavedPost saved);
        Task<SavedPost?> GetAsync(string userId, Guid postId);
        Task<List<Post>> GetSavedPostsAsync(string userId, int page);
    }
}