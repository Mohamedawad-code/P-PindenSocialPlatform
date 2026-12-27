using Microsoft.AspNetCore.Identity;

namespace PåPindenSocialPlatform.Model
{
    public class User : IdentityUser
    {
        public string? Bio { get; set; }
    }
}
