using Microsoft.AspNetCore.Components;
using MinhaCasaMinhaDivida.Helpers;
using MinhaCasaMinhaDivida.Helpers.Locations;
using MinhaCasaMinhaDivida.Models.Locations;
using MudBlazor;

namespace MinhaCasaMinhaDivida.Components.Pages.Location
{
    public partial class LocationForm
    {
        [Parameter] public bool IsEdit { get; set; }
        [Parameter] public int? AdministrativeLocationId { get; set; }
        [Parameter] public EventCallback OnSaved { get; set; }

        // ===== ENTIDADES SELECIONADAS =====
        Country? SelectedCountry;
        State? SelectedState;
        City? SelectedCity;
        CityRegion? SelectedRegion;

        int? EditingNeighborhoodId; // 🆕 usado no Edit

        // ===== AUTOCOMPLETE ITEMS =====
        AutocompleteItem<Country>? SelectedCountryItem;
        AutocompleteItem<State>? SelectedStateItem;
        AutocompleteItem<City>? SelectedCityItem;
        AutocompleteItem<CityRegion>? SelectedRegionItem;

        string CountryText = "";
        string StateText = "";
        string CityText = "";
        string RegionText = "";
        string Neighborhood = "";

        MudAutocomplete<AutocompleteItem<Country>>? CountryRef;
        MudAutocomplete<AutocompleteItem<State>>? StateRef;
        MudAutocomplete<AutocompleteItem<City>>? CityRef;
        MudAutocomplete<AutocompleteItem<CityRegion>>? RegionRef;
        MudTextField<string>? NeighborhoodRef;

        // ===== FLAGS =====
        bool HasCountry => SelectedCountry is not null;
        bool HasState => SelectedState is not null;
        bool HasCity => SelectedCity is not null;
        bool HasRegion => SelectedRegion is not null;

        bool AutoFillEnabled = true;
        bool IsSubmitting;

        string? NeighborhoodError;

        // ===== DISPLAY =====
        string DisplayName =>
            string.Join(" ",
                new[]
                {
                    Neighborhood,
                    SelectedRegion is not null ? $"- {SelectedRegion.Name}" : null,
                    SelectedCity is not null ? $"/ {SelectedCity.Name}" : null,
                    SelectedState is not null ? $"- {SelectedState.Name}" : null,
                    SelectedCountry is not null ? $", {SelectedCountry.Name}" : null
                }.Where(x => !string.IsNullOrWhiteSpace(x)));

        // =====================================================
        // INIT
        // =====================================================

        protected override async Task OnParametersSetAsync()
        {
            if (IsEdit && AdministrativeLocationId.HasValue)
            {
                await LoadForEditAsync(AdministrativeLocationId.Value);
            }
            else if (!IsEdit)
            {
                await ApplyAutoFillAsync();
            }
        }

        async Task LoadForEditAsync(int id)
        {
            var admin = await LocationService.GetAdministrativeLocationByIdAsync(id);

            if (admin is null)
            {
                Snackbar.Add("Localização não encontrada.", Severity.Error);
                return;
            }

            SelectedCountry = admin.Country;
            SelectedState = admin.State;
            SelectedCity = admin.City;
            SelectedRegion = admin.CityRegion;
            EditingNeighborhoodId = admin.Neighborhood.Id;

            CountryText = admin.Country.Name;
            StateText = admin.State.Name;
            CityText = admin.City.Name;
            RegionText = admin.CityRegion.Name;
            Neighborhood = admin.Neighborhood.Name;

            SelectedCountryItem = new AutocompleteItem<Country>
            {
                Entity = admin.Country,
                Text = admin.Country.Name
            };

            SelectedStateItem = new AutocompleteItem<State>
            {
                Entity = admin.State,
                Text = admin.State.Name
            };

            SelectedCityItem = new AutocompleteItem<City>
            {
                Entity = admin.City,
                Text = admin.City.Name
            };

            SelectedRegionItem = new AutocompleteItem<CityRegion>
            {
                Entity = admin.CityRegion,
                Text = admin.CityRegion.Name
            };

        }

        // =====================================================
        // SEARCH
        // =====================================================

        async Task<IEnumerable<AutocompleteItem<Country>>> SearchCountries(string value, CancellationToken _)
        {
            var results = await LocationService.GetCountriesAsync(value);

            var items = results
                .Select(c => new AutocompleteItem<Country>{ Entity = c, Text = c.Name })
                .ToList();

            AddCreateOption(items, value);
            return items;
        }

        async Task<IEnumerable<AutocompleteItem<State>>> SearchStates(string value, CancellationToken _)
        {
            if (!HasCountry) return Enumerable.Empty<AutocompleteItem<State>>();

            var results = await LocationService.GetStatesAsync(SelectedCountry!.Id, value);

            var items = results
                .Select(s => new AutocompleteItem<State> { Entity = s, Text = s.Name })
                .ToList();

            AddCreateOption(items, value);
            return items;
        }

        async Task<IEnumerable<AutocompleteItem<City>>> SearchCities(string value, CancellationToken _)
        {
            if (!HasState) return Enumerable.Empty<AutocompleteItem<City>>();

            var results = await LocationService.GetCitiesAsync(SelectedState!.Id, value);

            var items = results
                .Select(c => new AutocompleteItem<City>{ Entity = c, Text = c.Name })
                .ToList();

            AddCreateOption(items, value);
            return items;
        }

        async Task<IEnumerable<AutocompleteItem<CityRegion>>> SearchRegions(string value, CancellationToken _)
        {
            if (!HasCity) return Enumerable.Empty<AutocompleteItem<CityRegion>>();

            var results = await LocationService.GetRegionsAsync(SelectedCity!.Id, value);

            var items = results
                .Select(r => new AutocompleteItem<CityRegion>{ Entity = r, Text = r.Name })
                .ToList();

            AddCreateOption(items, value);
            return items;
        }

        // =====================================================
        // SELECT
        // =====================================================

        async Task OnCountrySelected(AutocompleteItem<Country>? item)
        {
            if (item is null) return;

            SelectedCountry = item.IsCreate
                ? await LocationService.GetOrCreateCountryAsync(ExtractCreateText(item.Text))
                : item.Entity!;

            SelectedCountryItem = new AutocompleteItem<Country>
            {
                Entity = SelectedCountry,
                Text = SelectedCountry.Name
            };
            CountryText = SelectedCountry.Name;

            ResetBelow(nameof(Country));
        }

        async Task OnStateSelected(AutocompleteItem<State>? item)
        {
            if (item is null || !HasCountry) return;

            SelectedState = item.IsCreate
                ? await LocationService.GetOrCreateStateAsync(
                    SelectedCountry!.Id,
                    ExtractCreateText(item.Text))
                : item.Entity!;

            SelectedStateItem = new AutocompleteItem<State>
            {
                Entity = SelectedState,
                Text = SelectedState.Name
            };
            StateText = SelectedState.Name;

            ResetBelow(nameof(State));
        }

        async Task OnCitySelected(AutocompleteItem<City>? item)
        {
            if (item is null || !HasState) return;

            SelectedCity = item.IsCreate
                ? await LocationService.GetOrCreateCityAsync(
                    SelectedState!.Id,
                    ExtractCreateText(item.Text))
                : item.Entity!;

            SelectedCityItem = new AutocompleteItem<City>
            {
                Entity = SelectedCity,
                Text = SelectedCity.Name
            };
            CityText = SelectedCity.Name;

            ResetBelow(nameof(City));
        }

        async Task OnRegionSelected(AutocompleteItem<CityRegion>? item)
        {
            if (item is null || !HasCity) return;

            SelectedRegion = item.IsCreate
                ? await LocationService.GetOrCreateRegionAsync(
                    SelectedCity!.Id,
                    ExtractCreateText(item.Text))
                : item.Entity!;

            SelectedRegionItem = new AutocompleteItem<CityRegion>
            {
                Entity = SelectedRegion,
                Text = SelectedRegion.Name
            };
            RegionText = SelectedRegion.Name;
        }

        // =====================================================
        // AUTOFILL (CREATE ONLY)
        // =====================================================

        async Task ApplyAutoFillAsync()
        {
            CountryText = "Brasil";
            StateText = "Santa Catarina";
            CityText = "Florianópolis";

            SelectedCountry = await LocationService.GetCountryByNameAsync("Brasil");
            if (SelectedCountry is null)
            {
                Snackbar.Add("País 'Brasil' não encontrado.", Severity.Warning);
                return;
            }

            SelectedCountryItem = new AutocompleteItem<Country>
            {
                Entity = SelectedCountry,
                Text = SelectedCountry.Name
            };

            SelectedState = await LocationService
                .GetStateByNameAsync(SelectedCountry.Id, "Santa Catarina");
            if (SelectedState is null)
            {
                Snackbar.Add("Estado 'Santa Catarina' não encontrado.", Severity.Warning);
                return;
            }

            SelectedStateItem = new AutocompleteItem<State>
            {
                Entity = SelectedState,
                Text = SelectedState.Name
            };

            SelectedCity = await LocationService
                .GetCityByNameAsync(SelectedState.Id, "Florianópolis");

            if (SelectedCity is not null)
            {
                SelectedCityItem = new AutocompleteItem<City>
                {
                    Entity = SelectedCity,
                    Text = SelectedCity.Name
                };
            }
        }


        // =====================================================
        // VALIDATION
        // =====================================================

        async Task<bool> ValidateNeighborhoodAsync()
        {
            if (!HasRegion || string.IsNullOrWhiteSpace(Neighborhood))
                return true;

            var exists = await LocationService.AdministrativeLocationExistsAsync(
                SelectedRegion!.Id,
                Neighborhood,
                IsEdit ? AdministrativeLocationId : null);


            if (exists)
            {
                NeighborhoodError = "Já existe uma localização administrativa com esse bairro nessa região.";
                return false;
            }

            NeighborhoodError = null;
            return true;
        }


        // =====================================================
        // SAVE (CREATE + EDIT)
        // =====================================================

        async Task SaveAsync()
        {
            IsSubmitting = true;

            try
            {
                if (!HasCountry || !HasState || !HasCity)
                    return;

                if (!await ValidateNeighborhoodAsync())
                    return;

                if (IsEdit)
                {
                    if (!HasRegion)
                    {
                        Snackbar.Add("Selecione uma região válida.", Severity.Error);
                        return;
                    }

                    var neighborhood = await LocationService.GetOrCreateNeighborhoodAsync(
                        SelectedRegion!.Id,
                        Neighborhood
                    );

                    await LocationService.UpdateAdministrativeLocationAsync(
                        AdministrativeLocationId!.Value,
                        SelectedCountry!.Id,
                        SelectedState!.Id,
                        SelectedCity!.Id,
                        SelectedRegion.Id,
                        neighborhood.Id,
                        ""
                    );

                    Snackbar.Add("Localização atualizada com sucesso!", Severity.Success);
                }

                else
                {
                    await LocationService.CreateAsync(new CreateLocationDto
                    {
                        Country = SelectedCountry!.Name,
                        CountryCode = SelectedCountry.Code,
                        State = SelectedState!.Name,
                        StateCode = SelectedState.Code,
                        City = SelectedCity!.Name,
                        CityRegion = SelectedRegion?.Name ?? "",
                        Neighborhood = Neighborhood
                    });

                    Snackbar.Add("Localização criada com sucesso!", Severity.Success);

                    await ClearAfterCreateAsync();
                }


                await OnSaved.InvokeAsync();
            }
            catch (Exception ex)
            {
                Snackbar.Add(ex.Message, Severity.Error);
            }
            finally
            {
                IsSubmitting = false;
            }
        }

        // =====================================================
        // HELPERS
        // =====================================================

        void AddCreateOption<T>(List<AutocompleteItem<T>> items, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;

            if (!items.Any(i => i.Text.Equals(value, StringComparison.OrdinalIgnoreCase)))
            {
                items.Add(new AutocompleteItem<T>
                {
                    IsCreate = true,
                    Text = $"➕ Criar \"{value}\""
                });
            }
        }

        string ExtractCreateText(string text)
            => text.Replace("➕ Criar \"", "").TrimEnd('"');

        void ResetBelow(string level)
        {
            if (level == nameof(Country))
            {
                SelectedState = null;
                StateText = "";
                SelectedCity = null;
                CityText = "";
                SelectedRegion = null;
                RegionText = "";
                Neighborhood = "";
            }
            else if (level == nameof(State))
            {
                SelectedCity = null;
                CityText = "";
                SelectedRegion = null;
                RegionText = "";
                Neighborhood = "";
            }
            else if (level == nameof(City))
            {
                SelectedRegion = null;
                RegionText = "";
                Neighborhood = "";
            }
        }
        async Task ToggleAutoFill()
        {
            AutoFillEnabled = !AutoFillEnabled;

            if (AutoFillEnabled)
                await ApplyAutoFillAsync();
            else
                ClearAll();
        }
        void ClearAll()
        {
            SelectedCountry = null;
            SelectedState = null;
            SelectedCity = null;
            SelectedRegion = null;

            SelectedCountryItem = null;
            SelectedStateItem = null;
            SelectedCityItem = null;
            SelectedRegionItem = null;

            CountryText = "";
            StateText = "";
            CityText = "";
            RegionText = "";
            Neighborhood = "";

            NeighborhoodError = null;
        }

        async Task ClearAfterCreateAsync()
        {
            Neighborhood = "";
            NeighborhoodError = null;


            await Task.Yield(); // garante render

            if (AutoFillEnabled)
            {
                if (RegionRef is not null)
                    await RegionRef.FocusAsync();
            }
            else
            {
                //SelectedCountry = null;
                //SelectedState = null;
                //SelectedCity = null;

                //SelectedCountryItem = null;
                //SelectedStateItem = null;
                //SelectedCityItem = null;

                //CountryText = "";
                //StateText = "";
                //CityText = "";

                SelectedRegion = null;
                SelectedRegionItem = null;
                RegionText = "";

                if (CountryRef is not null)
                    await CountryRef.FocusAsync();
            }
        }


    }

}
