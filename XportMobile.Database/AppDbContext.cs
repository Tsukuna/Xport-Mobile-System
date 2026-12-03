using Microsoft.EntityFrameworkCore;
using XportMobile.Database.Entities;

namespace XportMobile.Database;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Phone> Phones => Set<Phone>();
    public DbSet<Sale> Sales => Set<Sale>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Phone>(entity =>
        {
            entity.ToTable("Phones");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Brand).HasMaxLength(100).IsRequired();
            entity.Property(p => p.Model).HasMaxLength(150).IsRequired();
            entity.Property(p => p.Storage).HasMaxLength(50).IsRequired();
            entity.Property(p => p.Color).HasMaxLength(50).IsRequired();
            entity.Property(p => p.CostPrice).HasColumnType("decimal(18,2)");
            entity.Property(p => p.SellingPrice).HasColumnType("decimal(18,2)");
            entity.Property(p => p.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.ToTable("Sales");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.UnitSoldPrice).HasColumnType("decimal(18,2)");
            entity.Property(s => s.CustomerName).HasMaxLength(150);
            entity.Property(s => s.Note).HasMaxLength(500);
            entity.HasIndex(s => s.SaleDate);

            entity.HasOne(s => s.Phone)
                .WithMany(p => p.Sales)
                .HasForeignKey(s => s.PhoneId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
