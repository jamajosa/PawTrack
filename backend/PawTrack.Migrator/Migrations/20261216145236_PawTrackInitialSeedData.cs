using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PawTrack.Migrator.Migrations
{
    /// <inheritdoc />
    public partial class PawTrackInitialSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Cats",
                columns: new[] { "Id", "BirthDate", "CreatedAt", "Name", "WeightInKg" },
                values: new object[,]
                {
                    { 1, new DateTime(2021, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Simba", 5m },
                    { 2, new DateTime(2022, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Luna", 4m },
                    { 3, new DateTime(2020, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milo", 6m }
                });

            migrationBuilder.InsertData(
                table: "FoodProducts",
                columns: new[] { "Id", "Brand", "Name", "PackageWeightInGrams" },
                values: new object[,]
                {
                    { 1, "Royal Canin", "Indoor Chicken", 2000 },
                    { 2, "Purina", "Sterilised Salmon", 1500 },
                    { 3, "Hill's", "Adult Turkey", 3000 }
                });

            migrationBuilder.InsertData(
                table: "ConsumingRates",
                columns: new[] { "Id", "CatId", "ConsumedAt", "FoodProductId", "WeightInGrams" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 1, 5, 8, 0, 0, 0, DateTimeKind.Unspecified), 1, 75 },
                    { 2, 2, new DateTime(2025, 1, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, 60 },
                    { 3, 3, new DateTime(2025, 1, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, 90 }
                });

            migrationBuilder.InsertData(
                table: "FoodPurchases",
                columns: new[] { "Id", "FoodProductId", "PriceInEuros", "PurchaseDate" },
                values: new object[,]
                {
                    { 1, 1, 24.99m, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 2, 19.50m, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ConsumingRates",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ConsumingRates",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ConsumingRates",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "FoodProducts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "FoodPurchases",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FoodPurchases",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cats",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cats",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cats",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "FoodProducts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FoodProducts",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
