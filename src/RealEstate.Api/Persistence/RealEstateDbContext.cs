using Microsoft.EntityFrameworkCore;
using RealEstate.Api.Persistence.Entities;

namespace RealEstate.Api.Persistence;

public class RealEstateDbContext : DbContext
{
    public RealEstateDbContext(DbContextOptions<RealEstateDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<PropertyListing> Properties => Set<PropertyListing>();
    public DbSet<ViewingAppointment> Viewings => Set<ViewingAppointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.FullName).IsRequired().HasMaxLength(120);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(160);
            entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(256);
            entity.Property(u => u.Role).IsRequired().HasMaxLength(30).HasDefaultValue("Customer");
            entity.Property(u => u.CreatedAtUtc).IsRequired();
            entity.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Agent>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasOne<User>().WithOne().HasForeignKey<Agent>(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.Property(a => a.FullName).IsRequired().HasMaxLength(120);
            entity.Property(a => a.Email).IsRequired().HasMaxLength(160);
            entity.Property(a => a.LicenseCode).IsRequired().HasMaxLength(40);
            entity.Property(a => a.IsActive).HasDefaultValue(true);
            entity.Property(a => a.CreatedAtUtc).IsRequired();
            entity.HasIndex(a => a.Email).IsUnique();
            entity.HasIndex(a => a.LicenseCode).IsUnique();
        });

        modelBuilder.Entity<PropertyListing>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Title).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Description).IsRequired().HasMaxLength(2000);
            entity.Property(p => p.City).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Address).IsRequired().HasMaxLength(300);
            entity.Property(p => p.ListingType).IsRequired().HasMaxLength(20).HasDefaultValue("Sale");
            entity.Property(p => p.ImageUrl).HasMaxLength(500);
            entity.Property(p => p.Currency).IsRequired().HasMaxLength(10);
            entity.Property(p => p.Price).HasPrecision(14, 2);
            entity.Property(p => p.IsAvailable).HasDefaultValue(true);
            entity.Property(p => p.CreatedAtUtc).IsRequired();
            entity.HasIndex(p => p.City);
            entity.HasIndex(p => p.ListingType);

            entity.HasOne(p => p.Agent)
                .WithMany(a => a.Properties)
                .HasForeignKey(p => p.AgentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ViewingAppointment>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.StartUtc).IsRequired().IsConcurrencyToken();
            entity.Property(v => v.AgentId).IsConcurrencyToken();
            entity.Property(v => v.CustomerUserId).IsConcurrencyToken();
            entity.Property(v => v.EndUtc).IsRequired();
            entity.Property(v => v.StatusBeforeLateCancel).HasConversion<string>();
            entity.Property(v => v.Status)
                .IsConcurrencyToken()
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(v => v.Notes).HasMaxLength(500);
            entity.Property(v => v.CreatedAtUtc).IsRequired();

            entity.HasOne(v => v.PropertyListing)
                .WithMany(p => p.Viewings)
                .HasForeignKey(v => v.PropertyListingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(v => v.Agent)
                .WithMany(a => a.Viewings)
                .HasForeignKey(v => v.AgentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(v => v.CustomerUser)
                .WithMany(u => u.Viewings)
                .HasForeignKey(v => v.CustomerUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
