namespace PåPindenSocialPlatform.Model
{
    public class Message
    {
        public Guid MessageId { get; set; }                      // primary key
        public string SenderId { get; set; } = string.Empty;     
        public string ReceiverId { get; set; } = string.Empty;   
        public string Text { get; set; } = string.Empty;
        public DateTime DateOfMessage { get; set; }
        public bool IsRead { get; set; }                         // false until the receiver opens the chat
    }
}
