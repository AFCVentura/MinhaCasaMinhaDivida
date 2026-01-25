using System.ComponentModel.DataAnnotations;

namespace MinhaCasaMinhaDivida.Models
{
    public class Location
    {
        public int Id { get; set; }

        [Required]
        public string Country { get; set; } = string.Empty;
        [Required]
        public string State { get; set; } = string.Empty;
        [Required]
        public string City { get; set; } = string.Empty;
        [Required]
        public string CityRegion { get; set; } = string.Empty;
        [Required]
        public string Neighborhood { get; set; } = string.Empty;

        // Auxiliar
        public string DisplayName =>
            $"{Neighborhood} - {CityRegion} / {City} - {State}, {Country}";
    }
}
