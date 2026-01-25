namespace MinhaCasaMinhaDivida.Models.Locations
{
    public class Country
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty; // BR, US, etc

        public ICollection<State> States { get; set; } = new List<State>();
    }
}
