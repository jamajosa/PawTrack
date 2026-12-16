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

        modelBuilder.Entity<Cat>().HasData(
               new Cat
               {
                   Id = 1,
                   Name = "Simba",
                   WeightInKg = 5,
                   BirthDate = new DateTime(2021, 5, 12),
                   CreatedAt = new DateTime(2025, 1, 1)
               },
               new Cat
               {
                   Id = 2,
                   Name = "Luna",
                   WeightInKg = 4,
                   BirthDate = new DateTime(2022, 8, 20),
                   CreatedAt = new DateTime(2025, 1, 1)
               },
               new Cat
               {
                   Id = 3,
                   Name = "Milo",
                   WeightInKg = 6,
                   BirthDate = new DateTime(2020, 3, 10),
                   CreatedAt = new DateTime(2025, 1, 1)
               }
           );

        modelBuilder.Entity<FoodProduct>().HasData(
            new FoodProduct
            {
                Id = 1,
                Name = "Indoor Chicken",
                Brand = "Royal Canin",
                PackageWeightInGrams = 2000
            },
            new FoodProduct
            {
                Id = 2,
                Name = "Sterilised Salmon",
                Brand = "Purina",
                PackageWeightInGrams = 1500
            },
            new FoodProduct
            {
                Id = 3,
                Name = "Adult Turkey",
                Brand = "Hill's",
                PackageWeightInGrams = 3000
            }
        );

        modelBuilder.Entity<FoodPurchase>().HasData(
            new FoodPurchase
            {
                Id = 1,
                FoodProductId = 1,
                PurchaseDate = new DateTime(2025, 1, 5),
                PriceInEuros = 24.99m
            },
            new FoodPurchase
            {
                Id = 2,
                FoodProductId = 2,
                PurchaseDate = new DateTime(2025, 1, 10),
                PriceInEuros = 19.50m
            }
        );

        modelBuilder.Entity<ConsumingRate>().HasData(
             new ConsumingRate
             {
                 Id = 1,
                 CatId = 1,
                 FoodProductId = 1,
                 WeightInGrams = 75,
                 ConsumedAt = new DateTime(2025, 1, 5, 8, 0, 0)
             },
             new ConsumingRate
             {
                 Id = 2,
                 CatId = 2,
                 FoodProductId = 2,
                 WeightInGrams = 60,
                 ConsumedAt = new DateTime(2025, 1, 5, 9, 0, 0)
             },
             new ConsumingRate
             {
                 Id = 3,
                 CatId = 3,
                 FoodProductId = 1,
                 WeightInGrams = 90,
                 ConsumedAt = new DateTime(2025, 1, 5, 10, 0, 0)
             }
         );
    }


}