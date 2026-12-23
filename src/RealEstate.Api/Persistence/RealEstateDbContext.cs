using Microsoft.EntityFrameworkCore;
using RealEstate.Api.Persistence.Entities;

namespace RealEstate.Api.Persistence;

public class RealEstateDbContext : DbContext
{
    public RealEstateDbContext(DbContextOptions<RealEstateDbContext> options)
        : base(options)
    {
    }

    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<PropertyListing> Properties => Set<PropertyListing>();
    public DbSet<ViewingAppointment> Viewings => Set<ViewingAppointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Agent>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.FullName).IsRequired().HasMaxLength(120);
            entity.Property(a => a.Email).IsRequired().HasMaxLength(160);
            entity.Property(a => a.LicenseCode).IsRequired().HasMaxLength(40);
            entity.HasIndex(a => a.LicenseCode).IsUnique();
        });

        modelBuilder.Entity<PropertyListing>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Title).IsRequired().HasMaxLength(200);
            entity.Property(p => p.City).IsRequired().HasMaxLength(100);
            entity.Property(p => p.ListingType).IsRequired().HasMaxLength(20);
            entity.Property(p => p.Currency).IsRequired().HasMaxLength(10);
            entity.Property(p => p.Price).HasPrecision(14, 2);

            entity.HasOne(p => p.Agent)
                .WithMany(a => a.Properties)
                .HasForeignKey(p => p.AgentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ViewingAppointment>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.VisitorName).IsRequired().HasMaxLength(120);
            entity.Property(v => v.Status).IsRequired().HasMaxLength(20);

            entity.HasOne(v => v.PropertyListing)
                .WithMany(p => p.Viewings)
                .HasForeignKey(v => v.PropertyListingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(v => v.Agent)
                .WithMany(a => a.Viewings)
                .HasForeignKey(v => v.AgentId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
