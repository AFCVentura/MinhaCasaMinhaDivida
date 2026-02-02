using Microsoft.AspNetCore.Components;
using MinhaCasaMinhaDivida.Components.Pages.Location.Details.Base;
using MinhaCasaMinhaDivida.Dtos.Locations.Details;
using MinhaCasaMinhaDivida.Helpers.Locations.Details;
using MinhaCasaMinhaDivida.Interfaces.Services;

namespace MinhaCasaMinhaDivida.Components.Pages.Location.Details.Implementation.Country
{
    public class CountryDetailsBase : BaseLocationDetails
    {
        [Inject]
        protected ILocationService LocationService { get; set; }

        protected override async Task<IReadOnlyList<LocationCardModel>> BuildCardsAsync()
        {
            return await LocationService.GenerateCards(Id, LocationTypes.countries);
        }

        protected override async Task LoadHeaderAsync()
        {
            var country = await LocationService.GetCountryByIdAsync(Id);
            Title = country.Name;
        }

        protected override async Task<LocationSubtitle> LoadSubtitles()
        {
            var country = await LocationService.GetCountryByIdAsync(Id);

            return new LocationSubtitle(
                text: "País");
        }
    }
}
