using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MinhaCasaMinhaDivida.Dtos.Locations;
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

        // ===== TEXTOS DOS AUTOCOMPLETE =====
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


        protected override async Task OnParametersSetAsync()
        {
            if (IsEdit && AdministrativeLocationId.HasValue)
                await LoadForEditAsync(AdministrativeLocationId.Value);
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

            CountryText = admin.Country.Name;
            StateText = admin.State.Name;
            CityText = admin.City.Name;
            RegionText = admin.CityRegion.Name;
            Neighborhood = admin.Neighborhood.Name;

            SelectedCountryItem = new(admin.Country, admin.Country.Name);
            SelectedStateItem = new(admin.State, admin.State.Name);
            SelectedCityItem = new(admin.City, admin.City.Name);
            SelectedRegionItem = new(admin.CityRegion, admin.CityRegion.Name);
        }

        // =====================================================
        // SEARCH FUNCTIONS
        // =====================================================

        async Task<IEnumerable<AutocompleteItem<Country>>> SearchCountries(string value, CancellationToken _)
        {
            var results = await LocationService.GetCountriesAsync(value);

            var items = results.Select(c => new AutocompleteItem<Country>
            {
                Entity = c,
                Text = c.Name
            }).ToList();

            AddCreateOption(items, value);
            return items;
        }


        async Task<IEnumerable<AutocompleteItem<State>>> SearchStates(string value, CancellationToken _)
        {
            if (!HasCountry)
                return Enumerable.Empty<AutocompleteItem<State>>();

            var results = await LocationService.GetStatesAsync(SelectedCountry!.Id, value);

            var items = results.Select(s => new AutocompleteItem<State>
            {
                Entity = s,
                Text = s.Name
            }).ToList();

            AddCreateOption(items, value);
            return items;
        }


        async Task<IEnumerable<AutocompleteItem<City>>> SearchCities(string value, CancellationToken _)
        {
            if (!HasState)
                return Enumerable.Empty<AutocompleteItem<City>>();

            var results = await LocationService.GetCitiesAsync(SelectedState!.Id, value);

            var items = results.Select(c => new AutocompleteItem<City>
            {
                Entity = c,
                Text = c.Name
            }).ToList();

            AddCreateOption(items, value);
            return items;
        }

        async Task<IEnumerable<AutocompleteItem<CityRegion>>> SearchRegions(string value, CancellationToken _)
        {
            if (!HasCity)
                return Enumerable.Empty<AutocompleteItem<CityRegion>>();

            var results = await LocationService.GetRegionsAsync(SelectedCity!.Id, value);

            var items = results.Select(c => new AutocompleteItem<CityRegion>
            {
                Entity = c,
                Text = c.Name
            }).ToList();

            AddCreateOption(items, value);
            return items;
        }

        // =====================================================
        // BLUR / RESET HIERÁRQUICO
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
            if (item is null || SelectedCountry is null) return;

            SelectedState = item.IsCreate
                ? await LocationService.GetOrCreateStateAsync(
                    SelectedCountry.Id,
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
            if (item is null || SelectedState is null) return;

            SelectedCity = item.IsCreate
                ? await LocationService.GetOrCreateCityAsync(
                    SelectedState.Id,
                    ExtractCreateText(item.Text))
                : item.Entity!;

            SelectedCityItem = new AutocompleteItem<City>
            {
                Entity = SelectedCity,
                Text = SelectedCity.Name
            };

            CityText = SelectedCity.Name;
        }
        async Task OnRegionSelected(AutocompleteItem<CityRegion>? item)
        {
            if (item is null || SelectedCity is null) return;

            SelectedRegion = item.IsCreate
                ? await LocationService.GetOrCreateRegionAsync(
                    SelectedCity.Id,
                    ExtractCreateText(item.Text))
                : item.Entity!;

            SelectedRegionItem = new AutocompleteItem<CityRegion>
            {
                Entity = SelectedRegion,
                Text = SelectedRegion.Name
            };

            RegionText = SelectedRegion.Name;
        }


        void OnCountryBlur(FocusEventArgs _)
        {
            if (string.IsNullOrWhiteSpace(CountryText))
            {
                SelectedCountry = null;
                SelectedCountryItem = null;
                ResetBelow(nameof(Country));
            }
            else
            {
                CountryText = SelectedCountry?.Name ?? CountryText;
            }
        }
        void OnStateBlur(FocusEventArgs _)
        {
            if (string.IsNullOrWhiteSpace(StateText))
            {
                SelectedState = null;
                SelectedStateItem = null;
                ResetBelow(nameof(State));
            }
            else
            {
                StateText = SelectedState?.Name ?? StateText;
            }
        }
        void OnCityBlur(FocusEventArgs _)
        {
            if (string.IsNullOrWhiteSpace(CityText))
            {
                SelectedCity = null;
                SelectedCityItem = null;
            }
            else
            {
                CityText = SelectedCity?.Name ?? CityText;
            }
        }
        void OnRegionBlur(FocusEventArgs _) => Neighborhood = "";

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

        // =====================================================
        // TEXT CHANGED HANDLERS
        // =====================================================

        void OnCountryTextChanged(string text)
        {
            CountryText = text;
            SelectedCountry = null;
            ResetBelow(nameof(Country));
        }

        void OnStateTextChanged(string text)
        {
            StateText = text;
            SelectedState = null;
            ResetBelow(nameof(State));
        }

        void OnCityTextChanged(string text)
        {
            CityText = text;
            SelectedCity = null;
            ResetBelow(nameof(City));
        }

        void OnRegionTextChanged(string text)
        {
            RegionText = text;
            SelectedRegion = null;
            Neighborhood = "";
        }

        // =====================================================
        // AUTOFILL
        // =====================================================

        protected override async Task OnInitializedAsync()
        {
            if (AutoFillEnabled)
                await ApplyAutoFillAsync();
        }

        async Task ApplyAutoFillAsync()
        {
            CountryText = "Brasil";
            StateText = "Santa Catarina";
            CityText = "Florianópolis";

            SelectedCountry = await LocationService.GetCountryByNameAsync("Brasil");
            if (SelectedCountry is null)
            {
                Snackbar.Add("País 'Brasil' não encontrado no banco.", Severity.Warning);
                return;
            }

            SelectedState = await LocationService
                .GetStateByNameAsync(SelectedCountry.Id, "Santa Catarina");
            if (SelectedState is null)
            {
                Snackbar.Add("Estado 'Santa Catarina' não encontrado no banco.", Severity.Warning);
                return;
            }

            SelectedCity = await LocationService
                .GetCityByNameAsync(SelectedState.Id, "Florianópolis");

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

            CountryText = "";
            StateText = "";
            CityText = "";
            RegionText = "";
            Neighborhood = "";

            NeighborhoodError = null;
        }

        // =====================================================
        // VALIDATION
        // =====================================================

        async Task<bool> ValidateNeighborhoodAsync()
        {
            if (!HasRegion || string.IsNullOrWhiteSpace(Neighborhood))
                return true;

            var exists = await LocationService.NeighborhoodExistsAsync(
                SelectedCountry!.Id,
                SelectedState!.Id,
                SelectedCity!.Id,
                SelectedRegion!.Id,
                Neighborhood);

            if (exists)
            {
                NeighborhoodError = "Já existe um bairro com esse nome nessa região.";
                return false;
            }

            NeighborhoodError = null;
            return true;
        }

        // =====================================================
        // CREATE
        // =====================================================

        async Task CreateLocationAsync()
        {
            IsSubmitting = true;

            try
            {
                if (!HasCountry || !HasState || !HasCity)
                    return;

                if (!await ValidateNeighborhoodAsync())
                    return;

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

                if (AutoFillEnabled)
                {
                    await ApplyAutoFillAsync();
                    SelectedRegion = null;
                    RegionText = "";
                    Neighborhood = "";

                    await FocusAsync(nameof(CityRegion)); // 🔥 FOCO NA REGIÃO
                }
                else
                {
                    ClearAll();
                    await FocusAsync(nameof(Country)); // 🔥 FOCO NO PAÍS
                }
            }
            catch (Exception ex)
            {
                Snackbar.Add($"Erro ao criar localização: {ex.Message}", Severity.Error);
            }
            finally
            {
                IsSubmitting = false;
            }
        }

        void AddCreateOption<T>(List<AutocompleteItem<T>> items, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            if (!items.Any(i =>
                    i.Text.Equals(value, StringComparison.OrdinalIgnoreCase)))
            {
                items.Add(new AutocompleteItem<T>
                {
                    IsCreate = true,
                    Text = $"➕ Criar \"{value}\""
                });
            }
        }


        string ExtractCreateText(string text)
        {
            return text.Replace("➕ Criar \"", "").TrimEnd('"');
        }

        async Task FocusAsync(string field)
        {
            await Task.Yield();

            switch (field)
            {
                case nameof(Country):
                    if (CountryRef is not null)
                        await CountryRef.FocusAsync();
                    break;

                case nameof(State):
                    if (StateRef is not null)
                        await StateRef.FocusAsync();
                    break;

                case nameof(City):
                    if (CityRef is not null)
                        await CityRef.FocusAsync();
                    break;

                case nameof(CityRegion):
                    if (RegionRef is not null)
                        await RegionRef.FocusAsync();
                    break;

                case nameof(Neighborhood):
                    if (NeighborhoodRef is not null)
                        await NeighborhoodRef.FocusAsync();
                    break;
            }
        }

    }
}