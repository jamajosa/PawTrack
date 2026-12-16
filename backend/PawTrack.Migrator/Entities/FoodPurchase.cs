using System;
using System.Collections.Generic;
using System.Text;

namespace PawTrack.Migrator.Entities
{
    public class FoodPurchase
    {

        public int Id { get; set; }

        public int FoodProductId { get; set; }
        public FoodProduct FoodProduct { get; set; } = null!;

        public DateTime PurchaseDate { get; set; }

        public Decimal PriceInEuros { get; set; }

    }
}
