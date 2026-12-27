namespace PåPindenSocialPlatform.Model
{
    public class Share
    {
        public Guid ShareId { get; set; }                        // primary key
        public string SenderId { get; set; } = string.Empty;     
        public string ReceiverId { get; set; } = string.Empty;   
        public Guid PostId { get; set; }                         
        public DateTime DateOfShare { get; set; }

        public Post Post { get; set; } = null!;                  // navigation property
    }
}
