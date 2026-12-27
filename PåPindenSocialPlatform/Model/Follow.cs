namespace PåPindenSocialPlatform.Model
{
    public class Follow
    {
        public string FollowerId { get; set; } = string.Empty;    // the user who follows
        public string FollowingId { get; set; } = string.Empty;   // the user being followed
        public DateTime DateOfFollow { get; set; }
    }
}
