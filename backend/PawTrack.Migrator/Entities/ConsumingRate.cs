using System;
using System.Collections.Generic;
using System.Text;

namespace PawTrack.Migrator.Entities
{
    public class ConsumingRate
    {
        public int Id { get; set; }

        public int CatId { get; set; }

        public Cat ConsumingCat { get; set; } = null!;

        public DateTime ConsumedAt { get; set; }

        public int FoodProductId { get; set; }

        public FoodProduct ProductConsumed { get; set; } = null!;

        public int WeightInGrams { get; set; }
    }
}
