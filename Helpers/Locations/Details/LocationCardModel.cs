using MinhaCasaMinhaDivida.Helpers.Locations.Details;

namespace MinhaCasaMinhaDivida.Helpers.Locations.Details
{
    /// <summary>
    /// Classe que representa um cartão de localização, contendo um título e uma lista de links relacionados.
    /// Exemplo: Se acesso os detalhes de Santa Catarina, cada cartão vai ter como título uma cidade desse estado e dentro do cartão haverão regiões dessas cidades.
    /// </summary>
    public class LocationCardModel
    {
        #region Título do Card
        // Nome da localização que será exibido como título do cartão, sempre filha direta do local da tela de details.
        public string ChildrenLocationName { get; set; } = default!;
        // Tipo da localização filha, usada na construção das URLs dos links.
        public LocationTypes ChildrenLocationType { get; set; }
        // Id da localização filha, usada na construção das URLs dos links.
        public int ChildrenLocationId { get; set; }
        // URL da localização filha.
        public string? ChildrenLocationUrl => $"/locations/{ChildrenLocationType}/{ChildrenLocationId}";
        #endregion

        #region Itens do Card
        // Lista de links
        public List<LocationLinkModel> Links { get; set; } = new();

        public LocationCardModel(string childrenLocationName, LocationTypes childrenLocationType, int childrenLocationId, List<LocationLinkModel> links)
        {
            ChildrenLocationName = childrenLocationName;
            ChildrenLocationType = childrenLocationType;
            ChildrenLocationId = childrenLocationId;
            Links = links;
        }
        #endregion


    }
}
