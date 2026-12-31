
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

    // Existing notification and admin tables
    public DbSet<Notification> Notifications { get; set; }

    public DbSet<AdminActivity> AdminActivities { get; set; }

    // New hospital tables
    public DbSet<Hospital> Hospitals { get; set; }

    public DbSet<BloodInventory> BloodInventories { get; set; }

    public DbSet<BloodRequest> BloodRequests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Notifications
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

        // Admin activities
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

        // Hospitals
        modelBuilder.Entity<Hospital>(entity =>
        {
            entity.HasKey(h => h.Id);

            entity.Property(h => h.Name)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(h => h.Email)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(h => h.Phone)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(h => h.Address)
                .IsRequired()
                .HasMaxLength(250);

            entity.Property(h => h.City)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(h => h.LicenseNumber)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(h => h.Email)
                .IsUnique();

            entity.HasIndex(h => h.LicenseNumber)
                .IsUnique();

            entity.HasIndex(h => h.City);
        });

        // Blood inventory
        modelBuilder.Entity<BloodInventory>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.HasOne(i => i.Hospital)
                .WithMany(h => h.BloodInventories)
                .HasForeignKey(i => i.HospitalId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(i => new
            {
                i.HospitalId,
                i.BloodGroup
            }).IsUnique();
        });

        // Blood requests
        modelBuilder.Entity<BloodRequest>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.PatientName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(r => r.ContactNumber)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(r => r.HospitalAddress)
                .IsRequired()
                .HasMaxLength(250);

            entity.Property(r => r.Notes)
                .HasMaxLength(500);

            entity.HasOne(r => r.Hospital)
                .WithMany(h => h.BloodRequests)
                .HasForeignKey(r => r.HospitalId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(r => r.HospitalId);

            entity.HasIndex(r => r.Status);
        });
    }
}