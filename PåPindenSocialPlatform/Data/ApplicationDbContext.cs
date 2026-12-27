using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PåPindenSocialPlatform.Model;

namespace PåPindenSocialPlatform.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Post> Posts { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<SavedPost> SavedPosts { get; set; }
        public DbSet<Follow> Follows { get; set; }
        public DbSet<Share> Shares { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Post: the author
            builder.Entity<Post>()
                .HasOne(p => p.Author)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Like: the pair of IDs is the key
            builder.Entity<Like>(e =>
            {
                e.HasKey(l => new { l.UserId, l.PostId });

                e.HasOne<User>().WithMany()
                    .HasForeignKey(l => l.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<Post>().WithMany()
                    .HasForeignKey(l => l.PostId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // SavedPost: the pair of IDs is the key
            builder.Entity<SavedPost>(e =>
            {
                e.HasKey(s => new { s.UserId, s.PostId });

                e.HasOne<User>().WithMany()
                    .HasForeignKey(s => s.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(s => s.Post).WithMany()
                    .HasForeignKey(s => s.PostId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Comment
            builder.Entity<Comment>(e =>
            {
                e.HasOne<User>().WithMany()
                    .HasForeignKey(c => c.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<Post>().WithMany()
                    .HasForeignKey(c => c.PostId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Follow: two IDs that both point to User
            builder.Entity<Follow>(e =>
            {
                e.HasKey(f => new { f.FollowerId, f.FollowingId });

                e.HasOne<User>().WithMany()
                    .HasForeignKey(f => f.FollowerId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<User>().WithMany()
                    .HasForeignKey(f => f.FollowingId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Share: sender and receiver both point to User
            builder.Entity<Share>(e =>
            {
                e.HasOne<User>().WithMany()
                    .HasForeignKey(s => s.SenderId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<User>().WithMany()
                    .HasForeignKey(s => s.ReceiverId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(s => s.Post).WithMany()
                    .HasForeignKey(s => s.PostId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Message: sender and receiver both point to User
            builder.Entity<Message>(e =>
            {
                e.HasOne<User>().WithMany()
                    .HasForeignKey(m => m.SenderId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<User>().WithMany()
                    .HasForeignKey(m => m.ReceiverId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(m => new { m.SenderId, m.ReceiverId, m.DateOfMessage });
            });
        }
    }
}