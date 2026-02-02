namespace MinhaCasaMinhaDivida.Models.Locations
{
    public class Neighborhood
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int CityRegionId { get; set; }
        public CityRegion CityRegion { get; set; } = null!;
        
    }
}
