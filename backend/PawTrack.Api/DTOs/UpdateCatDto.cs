namespace PawTrack.Api.DTOs
{
    public class UpdateCatDto
    {
        public decimal? WeightInKg { get; set; }

        public string? Name { get; set; }

        public DateTime? BirthDate { get; set; }
    }
}
