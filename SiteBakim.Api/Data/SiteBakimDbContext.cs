using Microsoft.EntityFrameworkCore;
using SiteBakim.Api.Entities;

namespace SiteBakim.Api.Data;

public class SiteBakimDbContext : DbContext
{
    public SiteBakimDbContext(DbContextOptions<SiteBakimDbContext> options) : base(options)
    {
    }

    public DbSet<MaintenanceRequest> MaintenanceRequests => Set<MaintenanceRequest>();
    public DbSet<MaintenanceNote> MaintenanceNotes => Set<MaintenanceNote>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MaintenanceRequest>(entity =>
        {
            entity.ToTable("maintenance_requests");
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Title).IsRequired().HasMaxLength(150);
            entity.Property(r => r.Description).IsRequired().HasMaxLength(1500);
            entity.Property(r => r.BlockName).IsRequired().HasMaxLength(20);
            entity.Property(r => r.AreaType).IsRequired().HasMaxLength(20).HasDefaultValue("DaireIci");
            entity.Property(r => r.Category).IsRequired().HasMaxLength(30).HasDefaultValue("Genel");
            entity.Property(r => r.Urgency).IsRequired().HasMaxLength(20).HasDefaultValue("Normal");
            entity.Property(r => r.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Beklemede");
            entity.Property(r => r.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(r => r.CreatedByUser)
                  .WithMany()
                  .HasForeignKey(r => r.CreatedByUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");
            entity.Property(r => r.Name).IsRequired().HasMaxLength(50);
            entity.HasData(
                new Role { Id = 1, Name = "RESIDENT", Description = "Arıza bildiren site sakini", CreatedAt = seedDate },
                new Role { Id = 2, Name = "MANAGER", Description = "Arızaları yöneten site yöneticisi", CreatedAt = seedDate }
            );
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            entity.Property(u => u.BlockName).HasMaxLength(20);
            entity.HasIndex(u => u.Email).IsUnique();

            entity.HasOne(u => u.Role)
                  .WithMany()
                  .HasForeignKey(u => u.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MaintenanceNote>(entity =>
        {
            entity.ToTable("maintenance_notes");
            entity.HasKey(n => n.Id);
            entity.Property(n => n.Message).IsRequired().HasMaxLength(2000);

            entity.HasOne(n => n.MaintenanceRequest)
                  .WithMany(r => r.Notes)
                  .HasForeignKey(n => n.MaintenanceRequestId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(n => n.SenderUser)
                  .WithMany()
                  .HasForeignKey(n => n.SenderUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
