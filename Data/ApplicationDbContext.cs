using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TempleCrowdManagement.Models;

namespace TempleCrowdManagement.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Place> Places => Set<Place>();
    public DbSet<Temple> Temples => Set<Temple>();
    public DbSet<VisitBooking> VisitBookings => Set<VisitBooking>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Place>(e =>
        {
            e.HasIndex(p => new { p.Name, p.State, p.Country });
            e.Property(p => p.Name).HasMaxLength(150);
            e.Property(p => p.State).HasMaxLength(100);
            e.Property(p => p.Country).HasMaxLength(100);
        });

        builder.Entity<Temple>(e =>
        {
            e.HasIndex(t => t.Name);
            e.Property(t => t.Name).HasMaxLength(200);
            e.Property(t => t.Location).HasMaxLength(300);

            e.HasOne(t => t.Place)
                .WithMany(p => p.Temples)
                .HasForeignKey(t => t.PlaceId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<VisitBooking>(e =>
        {
            e.HasIndex(v => new { v.UserId, v.TempleId, v.VisitDate })
                .IsUnique()
                .HasDatabaseName("IX_VisitBookings_User_Temple_Date");

            e.HasOne(v => v.User)
                .WithMany()
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(v => v.Temple)
                .WithMany(t => t.VisitBookings)
                .HasForeignKey(v => v.TempleId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
