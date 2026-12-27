namespace PåPindenSocialPlatform.Model
{
    public class Post
    {
        public Guid PostId { get; set; }                     // primary key, EF Core finds it by its name
        public string Title { get; set; } = string.Empty;
        public PostType PostType { get; set; }
        public string? MediaUrl { get; set; }                // null for text posts
        public string? Content { get; set; }                 // null for pure image or video posts
        public DateTime DateOfPost { get; set; }

        public string UserId { get; set; } = string.Empty;   // foreign key: the author's ID
        public User Author { get; set; } = null!;            // navigation property: the author

    }
}
