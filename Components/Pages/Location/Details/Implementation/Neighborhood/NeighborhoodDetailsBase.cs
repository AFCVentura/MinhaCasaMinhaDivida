using Microsoft.AspNetCore.Components;
using MinhaCasaMinhaDivida.Components.Pages.Location.Details.Base;
using MinhaCasaMinhaDivida.Dtos.Locations.Details;
using MinhaCasaMinhaDivida.Helpers.Locations.Details;
using MinhaCasaMinhaDivida.Interfaces.Services;

namespace MinhaCasaMinhaDivida.Components.Pages.Location.Details.Implementation.Neighborhood
{
    public class NeighborhoodDetailsBase : BaseLocationDetails
    {
        [Inject]
        public ILocationService LocationService { get; set; }
        protected override async Task<IReadOnlyList<LocationCardModel>> BuildCardsAsync()
        {
            return await LocationService.GenerateCards(Id, LocationTypes.neighborhoods);
        }

        protected override async Task LoadHeaderAsync()
        {
            var neighborhood = await LocationService.GetNeighborhoodByIdAsync(Id);
            Title = neighborhood.Name;
        }

        protected override async Task<LocationSubtitle> LoadSubtitles()
        {
            var neighborhood = await LocationService.GetNeighborhoodByIdAsync(Id);

            var region = await LocationService.GetCityRegionByIdAsync(neighborhood.CityRegionId);
            return new LocationSubtitle(
                "Bairro da região",
                region.Name,
                LocationTypes.regions,
                region.Id);
        }
    }
}
