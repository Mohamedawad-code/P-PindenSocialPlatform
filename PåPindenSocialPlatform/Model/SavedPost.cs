namespace PåPindenSocialPlatform.Model
{
    public class SavedPost
    {

        public string UserId { get; set; } = string.Empty;   // who saved the post
        public Guid PostId { get; set; }                     
        public DateTime DateOfSave { get; set; }

        public Post Post { get; set; } = null!;          

    }
}
