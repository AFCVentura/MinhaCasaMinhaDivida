using Microsoft.AspNetCore.Components;
using MinhaCasaMinhaDivida.Components.Pages.Location.Details.Base;
using MinhaCasaMinhaDivida.Dtos.Locations.Details;
using MinhaCasaMinhaDivida.Helpers.Locations.Details;
using MinhaCasaMinhaDivida.Interfaces.Services;

namespace MinhaCasaMinhaDivida.Components.Pages.Location.Details.Implementation.City
{
    public class CityDetailsBase : BaseLocationDetails
    {
        [Inject]
        public ILocationService LocationService { get; set; }
        protected override async Task<IReadOnlyList<LocationCardModel>> BuildCardsAsync()
        {
            return await LocationService.GenerateCards(Id, LocationTypes.cities);
        }

        protected override async Task LoadHeaderAsync()
        {
            var city = await LocationService.GetCityByIdAsync(Id);
            Title = city.Name;
        }

        protected override async Task<LocationSubtitle> LoadSubtitles()
        {
            var city = await LocationService.GetCityByIdAsync(Id);

            var state = await LocationService.GetStateByIdAsync(city.StateId);
            return new LocationSubtitle(
                "Cidade do estado",
                state.Name,
                LocationTypes.states,
                state.Id);
        }
    }
}
