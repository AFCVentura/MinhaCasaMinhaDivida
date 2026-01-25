namespace MinhaCasaMinhaDivida.Models.Locations
{
    public class AdministrativeLocation
    {
        public int Id { get; set; }

        public int CountryId { get; set; }
        public Country Country { get; set; } = null!;

        public int StateId { get; set; }
        public State State { get; set; } = null!;

        public int CityId { get; set; }
        public City City { get; set; } = null!;

        public int CityRegionId { get; set; }
        public CityRegion CityRegion { get; set; } = null!;

        public int NeighborhoodId { get; set; }
        public Neighborhood Neighborhood { get; set; } = null!;
        public string? Description { get; set; }

        public string DisplayName =>
            $"{Neighborhood.Name} - {CityRegion.Name} / {City.Name} - {State.Code}, {Country.Code}";
    }
}
