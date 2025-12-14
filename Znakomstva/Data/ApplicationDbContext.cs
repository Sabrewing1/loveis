// Data/ApplicationDbContext.cs
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Znakomstva.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<Interest> Interests { get; set; }
    public DbSet<UserInterest> UserInterests { get; set; }
    public DbSet<Message> Messages { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Конфигурация для UserProfile
        builder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.HasOne<ApplicationUser>()
                  .WithOne()
                  .HasForeignKey<UserProfile>(p => p.UserId);
        });

        // Конфигурация для связи многие-ко-многим UserProfile-Interest
        builder.Entity<UserInterest>()
            .HasKey(ui => new { ui.UserProfileId, ui.InterestId });

        builder.Entity<UserInterest>()
            .HasOne(ui => ui.UserProfile)
            .WithMany(up => up.UserInterests)
            .HasForeignKey(ui => ui.UserProfileId);

        builder.Entity<UserInterest>()
            .HasOne(ui => ui.Interest)
            .WithMany(i => i.UserInterests)
            .HasForeignKey(ui => ui.InterestId);

        // Конфигурация для Message
        builder.Entity<Message>()
            .HasOne(m => m.Sender)
            .WithMany(up => up.SentMessages)
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Message>()
            .HasOne(m => m.Receiver)
            .WithMany(up => up.ReceivedMessages)
            .HasForeignKey(m => m.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
