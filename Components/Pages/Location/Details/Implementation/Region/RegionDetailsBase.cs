using Microsoft.AspNetCore.Components;
using MinhaCasaMinhaDivida.Components.Pages.Location.Details.Base;
using MinhaCasaMinhaDivida.Dtos.Locations.Details;
using MinhaCasaMinhaDivida.Helpers.Locations.Details;
using MinhaCasaMinhaDivida.Interfaces.Services;

namespace MinhaCasaMinhaDivida.Components.Pages.Location.Details.Implementation.Region
{
    // Classe que implementa a classe de carregamento dos detalhes de uma localização, nesse caso, específico para regiões de cidades.
    public class RegionDetailsBase : BaseLocationDetails
    {
        [Inject]
        protected ILocationService LocationService { get; set; }
        protected override async Task<IReadOnlyList<LocationCardModel>> BuildCardsAsync()
        {
            return await LocationService.GenerateCards(Id, LocationTypes.regions);
        }

        protected override async Task LoadHeaderAsync()
        {
            var region = await LocationService.GetCityRegionByIdAsync(Id);
            Title = region.Name;
        }

        protected override async Task<LocationSubtitle> LoadSubtitles()
        {
            var region = await LocationService.GetCityRegionByIdAsync(Id);

            var city = await LocationService.GetCityByIdAsync(region.CityId);
            return new LocationSubtitle(
                "Região da cidade de",
                city.Name,
                LocationTypes.cities,
                city.Id);
        }

    }
}
