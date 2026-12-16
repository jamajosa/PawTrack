using Microsoft.EntityFrameworkCore;
using PawTrack.Migrator.Entities;

namespace PawTrack.Migrator.Data;

public class PawTrackDbContext : DbContext
{
    public PawTrackDbContext(DbContextOptions<PawTrackDbContext> options)
        : base(options)
    {
    }
    public DbSet<Cat> Cats => Set<Cat>();
    public DbSet<FoodProduct> FoodProducts => Set<FoodProduct>();
    public DbSet<FoodPurchase> FoodPurchases => Set<FoodPurchase>();
    public DbSet<ConsumingRate> ConsumingRates => Set<ConsumingRate>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cat -> ConsumingRate (1:N)
        modelBuilder.Entity<ConsumingRate>()
            .HasOne(cr => cr.ConsumingCat)
            .WithMany(c => c.ConsumingRates)
            .HasForeignKey(cr => cr.CatId)
            .OnDelete(DeleteBehavior.Cascade);

        // FoodProduct -> ConsumingRate (1:N)
        modelBuilder.Entity<ConsumingRate>()
            .HasOne(cr => cr.ProductConsumed)
            .WithMany(fp => fp.ConsumingRates)
            .HasForeignKey(cr => cr.FoodProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // FoodProduct -> FoodPurchase (1:N)
        modelBuilder.Entity<FoodPurchase>()
            .HasOne(fp => fp.FoodProduct)
            .WithMany(product => product.FoodPurchases)
            .HasForeignKey(fp => fp.FoodProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // Price configuratie
        modelBuilder.Entity<FoodPurchase>()
            .Property(fp => fp.PriceInEuros)
            .HasPrecision(10, 2);
    }
}