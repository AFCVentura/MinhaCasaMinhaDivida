using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MinhaCasaMinhaDivida.Models.Locations;
using MudBlazor;

namespace MinhaCasaMinhaDivida.Components.Pages.Location
{
    public partial class IndexLocation
    {
        private IEnumerable<AdministrativeLocation>? locations;
        private string? search;
        private string? sortColumn;
        private bool sortAsc = true;
        private bool isLoading;

        protected override async Task OnInitializedAsync()
        {
            await Load();
        }

        private async Task Load()
        {
            isLoading = true;

            locations = await LocationService.GetAllAsync(
                search,
                sortColumn,
                sortAsc);

            isLoading = false;
        }

        async Task HandleEnter(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
                await Load();
        }

        private RenderFragment SortIcon(string column) => builder =>
        {
            if (sortColumn != column)
                return;

            builder.OpenComponent<MudIcon>(0);
            builder.AddAttribute(1, "Icon",
                sortAsc
                    ? Icons.Material.Filled.ArrowUpward
                    : Icons.Material.Filled.ArrowDownward);
            builder.CloseComponent();
        };

        private async Task SortBy(string column)
        {
            if (sortColumn == column)
                sortAsc = !sortAsc;
            else
            {
                sortColumn = column;
                sortAsc = true;
            }

            await Load();
        }

        private void Create()
            => Nav.NavigateTo("/locations/create");

        private void Edit(int id)
            => Nav.NavigateTo($"/locations/edit/{id}");

        private void Delete(int id)
            => Nav.NavigateTo($"/locations/delete/{id}");
    }
}
