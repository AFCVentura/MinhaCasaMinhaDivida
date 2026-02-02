using MinhaCasaMinhaDivida.Helpers.Locations.Details;

namespace MinhaCasaMinhaDivida.Dtos.Locations.Details
{
    /// <summary>
    /// Objetivo: Criar subtítulo descrevendo o tipo da localização e seu objeto pai. Exemplo: "Estado do Brasil" onde "Brasil" é um link para a tela details do Brasil.
    /// </summary>
    public class LocationSubtitle
    {
        public string Text { get; set; } = default!; // Exemplo: "Estado do"
        public string? ParentName { get; set; } // Exemplo: "Brasil"
        public LocationTypes? ParentLocationType { get; set; } // Usado na construção da URL
        public int? ParentLocationId { get; set; } = default!; // Usado na construção da URL
        public string? Url => $"/locations/{ParentLocationType.ToString()}/{ParentLocationId}";
        public string? DisplayName => $"{Text} {ParentName}";

        public LocationSubtitle(string text)
        {
            Text = text;
        }

        public LocationSubtitle(string text, string parentName, LocationTypes parentLocationType, int parentLocationId)
        {
            Text = text;
            ParentName = parentName;
            ParentLocationType = parentLocationType;
            ParentLocationId = parentLocationId;
        }
    }


}
