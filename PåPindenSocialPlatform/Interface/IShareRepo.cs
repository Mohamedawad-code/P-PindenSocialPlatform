using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public interface IShareRepo
    {
        Task AddAsync(Share share);
        Task<List<Share>> GetByReceiverAsync(string userId, int page);
    }
}