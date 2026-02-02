namespace MinhaCasaMinhaDivida.Helpers.Locations
{
    public class LocationSearchOptions
    {
        public bool Country { get; set; } = true;
        public bool State { get; set; } = true;
        public bool City { get; set; } = true;
        public bool CityRegion { get; set; } = true;
        public bool Neighborhood { get; set; } = true;

        public bool IsDefault =>
            Country && State && City && CityRegion && Neighborhood;
    }

}
