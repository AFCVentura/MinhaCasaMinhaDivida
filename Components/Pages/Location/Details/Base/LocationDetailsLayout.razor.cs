using Microsoft.AspNetCore.Components;
using MinhaCasaMinhaDivida.Dtos.Locations.Details;
using MinhaCasaMinhaDivida.Helpers.Locations.Details;

namespace MinhaCasaMinhaDivida.Components.Pages.Location.Details.Base
{
    public partial class LocationDetailsLayout
    {
        [Parameter, EditorRequired]
        public bool IsLoading { get; set; }

        [Parameter, EditorRequired]
        public string Title { get; set; } = default!;

        [Parameter, EditorRequired]
        public LocationSubtitle Subtitle { get; set; } = default!;

        [Parameter, EditorRequired]
        public IReadOnlyList<LocationCardModel> Cards { get; set; }
            = [];
    }
}
