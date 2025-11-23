using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ReportingApp.Models;

namespace ReportingApp.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Report> Reports { get; set; } = null!;
    public DbSet<Notification> Notifications { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure Report entity
        builder.Entity<Report>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Message).IsRequired().HasMaxLength(2000);
            entity.Property(r => r.UserEmail).IsRequired().HasMaxLength(256);
            entity.Property(r => r.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

            entity.HasOne(r => r.User)
                  .WithMany(u => u.Reports)
                  .HasForeignKey(r => r.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Notification entity
        builder.Entity<Notification>(entity =>
        {
            entity.HasKey(n => n.Id);
            entity.Property(n => n.ReportContent).IsRequired().HasMaxLength(2000);
            entity.Property(n => n.ReportingUserEmail).IsRequired().HasMaxLength(256);
            entity.Property(n => n.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
            entity.Property(n => n.Status).HasDefaultValue(NotificationStatus.Unread);

            entity.HasOne(n => n.Report)
                  .WithOne(r => r.Notification)
                  .HasForeignKey<Notification>(n => n.ReportId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
