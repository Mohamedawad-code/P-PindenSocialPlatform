namespace PåPindenSocialPlatform.Model
{
    public class Comment
    {
        public Guid CommentId { get; set; }                  // primary key
        public string Content { get; set; } = string.Empty;
        public DateTime DateOfComment { get; set; }

        public string UserId { get; set; } = string.Empty;   // who wrote the comment (your diagram's UserIDCommenter)
        public Guid PostId { get; set; }                     // which post it's under
    }
}
