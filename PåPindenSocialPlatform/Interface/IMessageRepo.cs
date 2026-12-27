using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Repositories
{
    public interface IMessageRepo
    {
        Task AddAsync(Message message);
        Task<List<Message>> GetConversationAsync(string userId, string otherUserId, int page);
        Task<List<Message>> GetLatestPerChatAsync(string userId);
        Task<List<Message>> GetUnreadAsync(string receiverId, string senderId);
        Task UpdateAsync(Message message);
    }
}