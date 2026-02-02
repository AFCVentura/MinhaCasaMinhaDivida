using Microsoft.AspNetCore.Components;
using MinhaCasaMinhaDivida.Dtos.Locations.Details;
using MinhaCasaMinhaDivida.Helpers.Locations.Details;

namespace MinhaCasaMinhaDivida.Components.Pages.Location.Details.Base
{
    // Classe abstrata base que fornece a estrutura de carregamento dos dados na tela de detalhes de uma localização.
    public abstract class BaseLocationDetails : ComponentBase
    {
        [Parameter] public int Id { get; set; }

        protected bool IsLoading { get; set; } = true;

        protected string Title { get; set; } = default!;
        protected LocationSubtitle Subtitle { get; set; } = default!;

        protected IReadOnlyList<LocationCardModel> Cards { get; set; } = new List<LocationCardModel>();

        protected override async Task OnInitializedAsync()
        {
            await LoadHeaderAsync();
            Subtitle = await LoadSubtitles();
            Cards = await BuildCardsAsync();
            IsLoading = false;
        }

        protected abstract Task LoadHeaderAsync();
        protected abstract Task<LocationSubtitle> LoadSubtitles();
        protected abstract Task<IReadOnlyList<LocationCardModel>> BuildCardsAsync();
    }
}
