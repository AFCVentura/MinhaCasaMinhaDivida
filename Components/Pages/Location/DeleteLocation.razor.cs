using Microsoft.AspNetCore.Components;
using MinhaCasaMinhaDivida.Models.Locations;
using MudBlazor;

namespace MinhaCasaMinhaDivida.Components.Pages.Location
{
    public partial class DeleteLocation
    {
        [Parameter]
        public int Id { get; set; }

        protected AdministrativeLocation? Location { get; set; }


        protected bool IsLoading { get; set; } = true;
        protected bool IsDeleting { get; set; }

        protected string? LoadError { get; set; }
        protected string? DeleteError { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                Location = await LocationService.GetAdministrativeLocationByIdAsync(Id);

                if (Location is null)
                {
                    LoadError = "Localização não encontrada.";
                }
            }
            catch (Exception ex)
            {
                LoadError = ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }

        protected async Task ConfirmDeleteAsync()
        {
            if (Location is null)
                return;

            IsDeleting = true;
            DeleteError = null;

            try
            {
                await LocationService.DeleteAdministrativeLocationAsync(Location.Id);

                Snackbar.Add(
                    "Localização excluída com sucesso.",
                    Severity.Success,
                    config =>
                    {
                        config.ShowCloseIcon = true;
                        config.VisibleStateDuration = 3000;
                    });

                Nav.NavigateTo("/locations");
            }
            catch (Exception ex)
            {
                DeleteError = ex.Message;

                Snackbar.Add(
                    "Erro ao excluir a localização.",
                    Severity.Error,
                    config =>
                    {
                        config.ShowCloseIcon = true;
                        config.VisibleStateDuration = 5000;
                    });
            }
            finally
            {
                IsDeleting = false;
            }
        }


        protected void Cancel()
        {
            Nav.NavigateTo("/locations");
        }
    }
}
