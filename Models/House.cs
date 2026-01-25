namespace MinhaCasaMinhaDivida.Models
{
    public enum ListingType
    {
        Rent = 0,
        Sale = 1
    }

    public class House
    {
        public int Id { get; set; }
        // TODO Location

        public string Street { get; set; } = string.Empty;
        public string? Number { get; set; }

        public string? SourceUrl { get; set; }

        public string? PreviewTitle { get; set; }
        public string? PreviewImageUrl { get; set; }
        public string? SourceSite { get; set; }

        public ListingType ListingType { get; set; }
        public decimal? Price { get; set; }
        public int? Bedrooms { get; set; }
        public decimal? Area { get; set; }

        public string? Notes { get; set; }
    }
}
