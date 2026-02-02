using Microsoft.AspNetCore.Components;
using MinhaCasaMinhaDivida.Helpers.Locations.Details;

namespace MinhaCasaMinhaDivida.Components.Pages.Location.Details.Base
{
    public partial class LocationChildrenCard
    {
        [Parameter, EditorRequired]
        public LocationCardModel Model { get; set; } = default!;
    }
}