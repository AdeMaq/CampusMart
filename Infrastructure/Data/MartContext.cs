using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
namespace Infrastructure.Data
{
    public class MartContext : DbContext
    {
        public MartContext(DbContextOptions<MartContext> options) : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CampusMart;Integrated Security=True;";
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Listing> Listings { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<Follow> Follows { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();

                // Configure one-to-one relationship with Cart
                entity.HasOne(u => u.Cart)
                      .WithOne(c => c.User)
                      .HasForeignKey<Cart>(c => c.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Listing entity
            modelBuilder.Entity<Listing>(entity =>
            {
                entity.HasOne(l => l.User)
                      .WithMany(u => u.Listings)
                      .HasForeignKey(l => l.UserId)
                      .OnDelete(DeleteBehavior.Cascade); // If user is deleted, their listings are deleted

                entity.Property(l => l.Price).HasColumnType("decimal(10,2)");
            });

            // Configure ChatMessage entity
            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.HasOne(cm => cm.Sender)
                      .WithMany(u => u.SentMessages)
                      .HasForeignKey(cm => cm.SenderId)
                      .OnDelete(DeleteBehavior.Restrict); // Don't delete messages if sender is deleted

                entity.HasOne(cm => cm.Receiver)
                      .WithMany(u => u.ReceivedMessages)
                      .HasForeignKey(cm => cm.ReceiverId)
                      .OnDelete(DeleteBehavior.Restrict); // Don't delete messages if receiver is deleted

                entity.HasOne(cm => cm.Listing)
                      .WithMany(l => l.Messages)
                      .HasForeignKey(cm => cm.ListingId)
                      .OnDelete(DeleteBehavior.Cascade); // Delete messages if listing is deleted
            });

            // Configure Follow entity
            modelBuilder.Entity<Follow>(entity =>
            {
                entity.HasOne(f => f.Follower)
                      .WithMany(u => u.Following)
                      .HasForeignKey(f => f.FollowerId)
                      .OnDelete(DeleteBehavior.Cascade); // If follower is deleted, delete their follows

                entity.HasOne(f => f.Followed)
                      .WithMany(u => u.Followers)
                      .HasForeignKey(f => f.FollowedId)
                      .OnDelete(DeleteBehavior.Restrict); // Don't cascade if followed user is deleted

                // Ensure unique follower-followed pairs
                entity.HasIndex(f => new { f.FollowerId, f.FollowedId }).IsUnique();
            });

            // Configure Cart and CartItem entities
            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.HasOne(ci => ci.Cart)
                      .WithMany(c => c.Items)
                      .HasForeignKey(ci => ci.CartId)
                      .OnDelete(DeleteBehavior.Cascade); // Delete items if cart is deleted

                entity.HasOne(ci => ci.Listing)
                      .WithMany(l => l.CartItems)
                      .HasForeignKey(ci => ci.ListingId)
                      .OnDelete(DeleteBehavior.Restrict); // Don't delete cart items if listing is deleted
            });

            // Configure Favorite entity
            modelBuilder.Entity<Favorite>(entity =>
            {
                entity.HasOne(f => f.User)
                      .WithMany(u => u.Favorites)
                      .HasForeignKey(f => f.UserId)
                      .OnDelete(DeleteBehavior.ClientCascade); // Changed from Cascade

                entity.HasOne(f => f.Listing)
                      .WithMany(l => l.Favorites)
                      .HasForeignKey(f => f.ListingId)
                      .OnDelete(DeleteBehavior.Cascade); // Keep this as Cascade

                entity.HasIndex(f => new { f.UserId, f.ListingId }).IsUnique();
            });

            // Configure Rating entity
            modelBuilder.Entity<Rating>(entity =>
            {
                entity.HasOne(r => r.Rater)
                      .WithMany(u => u.RatingsGiven)
                      .HasForeignKey(r => r.RaterId)
                      .OnDelete(DeleteBehavior.Restrict); // Don't delete ratings if rater is deleted

                entity.HasOne(r => r.Ratee)
                      .WithMany(u => u.RatingsReceived)
                      .HasForeignKey(r => r.RateeId)
                      .OnDelete(DeleteBehavior.Restrict); // Don't delete ratings if ratee is deleted
                entity.HasIndex(r => new { r.RaterId, r.RateeId }).IsUnique();
            });

            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasOne(n => n.User)
                      .WithMany() // Assuming User doesn't have a Notifications collection
                      .HasForeignKey(n => n.UserId)
                      .OnDelete(DeleteBehavior.Cascade); // Or Restrict if you prefer
            });
            SeedData(modelBuilder);
        }
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Add any initial seed data here if needed
            // For example:
            // modelBuilder.Entity<User>().HasData(
            //     new User { Id = 1, FullName = "Admin", Email = "admin@example.com", ... }
            // );
        }
    }
}
