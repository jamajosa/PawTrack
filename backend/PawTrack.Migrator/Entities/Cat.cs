using System;
using System.Collections.Generic;
using System.Text;

namespace PawTrack.Migrator.Entities
{
    public class Cat
    {
        public int Id { get; set; }

        public Decimal WeightInKg { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateTime? BirthDate { get; set; } = null;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ConsumingRate> ConsumingRates { get; set; }
        = new List<ConsumingRate>();
    }
}
