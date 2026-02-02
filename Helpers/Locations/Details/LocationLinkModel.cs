using MinhaCasaMinhaDivida.Helpers.Locations.Details;

namespace MinhaCasaMinhaDivida.Helpers.Locations.Details
{
    /// <summary>
    /// Classe que representa um item dentro de um card de localização, contendo uma URL e possivelmente filhos.
    /// </summary>
    public class LocationLinkModel
    {
        #region Url
        // Id usado na URL da localização.
        public int LocationId { get; set; }
        // Tipo de localização usado na URL.
        public LocationTypes LocationType { get; set; }
        // Texto exibido para o link.
        public string LocationText { get; set; } = default!;
        // URL construída para a localização.
        public string LocationUrl => $"/locations/{LocationType}/{LocationId}";
        #endregion

        #region Childrens
        // Lista de filhos dessa localização.
        public List<LocationLinkModel> Children { get; set; } = new();

        // Se a lista não existe ou tá vazia, não tem dropdown
        public bool HasDropdown => Children is not null && Children.Count() != 0 ? true : false;
        public LocationLinkModel(int locationId, LocationTypes locationType, string locationText)
        {
            LocationId = locationId;
            LocationType = locationType;
            LocationText = locationText;
        }
        // Only for neighborhoods


        #endregion


    }

}
