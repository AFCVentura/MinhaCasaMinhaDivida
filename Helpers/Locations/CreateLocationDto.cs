namespace MinhaCasaMinhaDivida.Helpers.Locations
{
    public class CreateLocationDto
    {
        public string Country { get; set; } = "";
        public string CountryCode { get; set; } = "";
        public string State { get; set; } = "";
        public string StateCode { get; set; } = "";
        public string City { get; set; } = "";
        public string CityRegion { get; set; } = "";
        public string Neighborhood { get; set; } = "";
        public string Description { get; set; } = "";
        public void Normalize()
        {
            Country = Country.Trim();
            CountryCode = CountryCode.Trim().ToUpperInvariant();

            State = State.Trim();
            StateCode = StateCode.Trim().ToUpperInvariant();

            City = City.Trim();
            CityRegion = CityRegion.Trim();
            Neighborhood = Neighborhood.Trim();

            Description = string.IsNullOrWhiteSpace(Description)
                ? ""
                : Description.Trim();
        }
    }
}
