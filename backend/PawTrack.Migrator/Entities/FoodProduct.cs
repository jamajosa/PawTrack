using System;
using System.Collections.Generic;
using System.Text;

namespace PawTrack.Migrator.Entities
{
    public class FoodProduct
    {
        public int Id { get; set; }

        public int PackageWeightInGrams { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Brand { get; set; } = string.Empty;

        public ICollection<ConsumingRate> ConsumingRates { get; set; }
        = new List<ConsumingRate>();

        public ICollection<FoodPurchase> FoodPurchases { get; set; }
            = new List<FoodPurchase>();
    }
}
