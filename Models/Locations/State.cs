namespace MinhaCasaMinhaDivida.Models.Locations
{
    public class State
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty; // SC, SP, etc

        public int CountryId { get; set; }
        public Country Country { get; set; } = null!;

        public ICollection<City> Cities { get; set; } = new List<City>();
    }
}
