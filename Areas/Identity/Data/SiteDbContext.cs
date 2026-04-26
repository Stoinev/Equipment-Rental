using durjaven.Areas.Identity.Data;
using durjaven.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace durjaven.Data;

public class SiteDbContext : IdentityDbContext<siteUser>
{
    public SiteDbContext(DbContextOptions<SiteDbContext> options)
        : base(options)
    {

    }
    public DbSet<EquipmentItem> EquipmentItems { get; set; }
    public DbSet<RentalRequest> RentalRequests { get; set; }
    public DbSet<RentalRequestItem> RentalRequestItems { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<RentalRequestItem>()
            .HasKey(ri => new { ri.RentalRequestId, ri.EquipmentItemId });

        builder.Entity<RentalRequestItem>()
            .HasOne(ri => ri.RentalRequest)
            .WithMany(r => r.RentalRequestItems)
            .HasForeignKey(ri => ri.RentalRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RentalRequestItem>()
            .HasOne(ri => ri.EquipmentItem)
            .WithMany(e => e.RentalRequestItems)
            .HasForeignKey(ri => ri.EquipmentItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RentalRequest>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<EquipmentItem>()
            .Property(e => e.Name)
            .HasMaxLength(64);

        builder.Entity<EquipmentItem>()
            .Property(e => e.Description)
            .HasMaxLength(255);
    }
}
