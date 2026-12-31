
using LifeLink.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace LifeLink.Api.Data;

public class LifeLinkDbContext : DbContext
{
    public LifeLinkDbContext(
        DbContextOptions<LifeLinkDbContext> options)
        : base(options)
    {
    }

    // Module 6: Notifications and Admin
    public DbSet<Notification> Notifications { get; set; }

    public DbSet<AdminActivity> AdminActivities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Notification configuration
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(n => n.Id);

            entity.Property(n => n.Title)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(n => n.Message)
                .IsRequired()
                .HasMaxLength(1000);

            entity.Property(n => n.ErrorMessage)
                .HasMaxLength(1000);

            entity.HasIndex(n => n.RecipientUserId);

            entity.HasIndex(n => new
            {
                n.RecipientUserId,
                n.IsRead
            });

            entity.HasIndex(n => n.CreatedAt);
        });

        // Admin activity configuration
        modelBuilder.Entity<AdminActivity>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Action)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(a => a.Description)
                .HasMaxLength(1000);

            entity.HasIndex(a => a.AdminUserId);

            entity.HasIndex(a => a.CreatedAt);
        });
    }
}
