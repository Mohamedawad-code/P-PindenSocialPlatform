using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public interface IFollowRepo
    {
        Task AddAsync(Follow follow);
        Task DeleteAsync(Follow follow);
        Task<Follow?> GetAsync(string followerId, string followingId);
        Task<List<string>> GetFollowingIdsAsync(string userId);
        Task<List<string>> GetFollowerIdsAsync(string userId);
        Task<int> CountFollowersAsync(string userId);
        Task<int> CountFollowingAsync(string userId);
    }
}