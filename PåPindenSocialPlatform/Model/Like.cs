namespace PåPindenSocialPlatform.Model
{
    public class Like
    {
        public string UserId { get; set; } = string.Empty;   
        public Guid PostId { get; set; }                    
        public DateTime DateOfLike { get; set; }
    }
}
