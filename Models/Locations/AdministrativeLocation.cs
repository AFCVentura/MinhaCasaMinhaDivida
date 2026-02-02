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

        // Propriedade usada para mostrar o local para o usuário
        public string DisplayName =>
            $"{Neighborhood?.Name ?? "?"} - {CityRegion?.Name ?? "?"} / " +
            $"{City?.Name ?? "?"} - {State?.Name ?? "?"}, {Country?.Name ?? "?"}";

        // Propriedade usada na busca do Google Maps, bairros podem ser diferentes as vezes e regiões da cidade não são marcadas, então removi
        public string SearchName =>
            $"{City?.Name ?? " "}, {State?.Name ?? " "}, {Country?.Name ?? " "}";


    }
}
