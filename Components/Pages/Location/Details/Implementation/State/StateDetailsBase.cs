using Microsoft.AspNetCore.Components;
using MinhaCasaMinhaDivida.Components.Pages.Location.Details.Base;
using MinhaCasaMinhaDivida.Dtos.Locations.Details;
using MinhaCasaMinhaDivida.Helpers.Locations.Details;
using MinhaCasaMinhaDivida.Interfaces.Services;

namespace MinhaCasaMinhaDivida.Components.Pages.Location.Details.Implementation.State
{
    public class StateDetailsBase : BaseLocationDetails
    {
        [Inject]
        public ILocationService LocationService { get; set; }
        protected override async Task<IReadOnlyList<LocationCardModel>> BuildCardsAsync()
        {
            return await LocationService.GenerateCards(Id, LocationTypes.states);
        }

        protected override async Task LoadHeaderAsync()
        {
            var state = await LocationService.GetStateByIdAsync(Id);
            Title = state.Name;
        }

        protected override async Task<LocationSubtitle> LoadSubtitles()
        {
            var state = await LocationService.GetStateByIdAsync(Id);

            var country = await LocationService.GetCountryByIdAsync(state.CountryId);
            return new LocationSubtitle(
                "Estado do país", 
                country.Name, 
                LocationTypes.countries, 
                country.Id);
        }
    }
}
