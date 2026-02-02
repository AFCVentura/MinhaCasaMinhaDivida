using Microsoft.AspNetCore.Components;
using MinhaCasaMinhaDivida.Helpers;
using MinhaCasaMinhaDivida.Models.Houses;
using MinhaCasaMinhaDivida.Models.Locations;
using MudBlazor;

namespace MinhaCasaMinhaDivida.Components.Pages.House
{
    public partial class HouseForm
    {
        [Parameter, EditorRequired]
        public bool IsEdit { get; set; }

        // Entidade principal
        public Models.Houses.House House { get; set; } = new Models.Houses.House();

        protected override void OnInitialized()
        {
            House ??= new Models.Houses.House();
            Address ??= new Address();
            HouseSource ??= new HouseSource();
        }

        // Método do submit final
        async Task SaveHouse()
        {
            if (IsCreatingHouseSource)
            {
                HouseSource = await HouseSourceService.GetOrCreateHouseSource(HouseSource);
            }
            // TODO Criar casa, imobiliária, endereço, fonte do anúncio, etc.

            House.RealEstateAgency = RealEstateAgency;
            House.RealEstateAgencyId = RealEstateAgency.Id;

            House.HouseSource = HouseSource;
            House.HouseSourceId = HouseSource.Id;

            Address.AdministrativeLocation = SelectedAdministrativeLocationItem!;
            Address.AdministrativeLocationId = SelectedAdministrativeLocationItem!.Id;
            House.Address = Address;
            House.AddressId = Address.Id;

            //await HouseService.SaveHouse(House);
        }


        #region AdministrativeLocation MudAutoComplete
        // Ref ao MudAutoComplete
        public MudAutocomplete<AdministrativeLocation>? AdministrativeLocationRef { get; set; }

        // Texto escrito no MudAutoComplete
        public string AdministrativeLocationText { get; set; } = string.Empty;

        // Item selecionado pelo usuário no MudAutoComplete
        public AdministrativeLocation? SelectedAdministrativeLocationItem { get; set; }

        // Booleano que verifica se um item foi selecionado pelo usuário, o que libera os inputs de rua, cep, número e complemento.
        public bool HasAdministrativeLocation => SelectedAdministrativeLocationItem is not null;

        // Método para quando o usuário seleciona um item ou clica no x
        async Task OnAdministrativeLocationSelected(AdministrativeLocation? item)
        {
            if (item is null)
            {
                SelectedAdministrativeLocationItem = null;
                AdministrativeLocationText = string.Empty;
                Address = new Address();
                CurrentMapQuery = string.Empty;
                return;
            }

            SelectedAdministrativeLocationItem = item;
            AdministrativeLocationText = item.DisplayName;

            Address ??= new Address();
            Address.AdministrativeLocation = item;
            Address.AdministrativeLocationId = item.Id;
        }

        // Método que busca enquanto o usuário digita
        async Task<IEnumerable<AdministrativeLocation>> SearchAdministrativeLocation(string value, CancellationToken _)
        {
            var results = await LocationService.GetAdministrativeLocationsAsync(value);

            return results.ToList();
        }
        #endregion
        
        #region Address Fields
        // Entidade que guarda os valores preenchidos em Rua, Número, CEP e Complemento, bem como a AdministrativeLocation selecionada
        public Address Address { get; set; } = new();

        // Usado para verificar se o botão de buscar pode ser habilitado e para montar a query do Maps
        public bool HasStreet => !string.IsNullOrWhiteSpace(Address.Street);

        // Usado para verificar se o botão de buscar pode ser habilitado e para montar a query do Maps
        public bool HasNumber => !string.IsNullOrWhiteSpace(Address.Number);

        // Usado para verificar se o botão de buscar pode ser habilitado e para montar a query do Maps
        public bool HasZipCode => !string.IsNullOrWhiteSpace(Address.ZipCode);
        #endregion
        
        #region Google Maps Embed
        // Query feita em tempo real usada para montar a final
        private string? AddressQueryRaw
        {
            get
            {
                // Para buscar, é preciso haver a região administrative e a rua no mínimo
                if (!HasAdministrativeLocation|| !HasStreet)
                    return null;

                // Lista que servirá para montar a string
                var parts = new List<string>();
                
                // Adiciona número e rua
                parts.Add($"{Address.Street}");

                // Se tem número, vai apontar pro local exato, se não, apenas pra rua
                if (HasNumber)
                    parts.Add($"{Address.Number}");
               
                // CEP ajuda bastante, se existir
                if (HasZipCode)
                    parts.Add(Address.ZipCode);

                // Contexto administrativo (cidade, estado, país)
                if (Address.AdministrativeLocation != null)
                    parts.Add(Address.AdministrativeLocation.SearchName);

                return string.Join(", ", parts);
            }
        }
        // Query final usada no Maps
        private string? CurrentMapQuery { get; set; }
        
        // Método que define a query final usada no Maps
        private void SearchOnMap()
        {
            if (AddressQueryRaw is null)
                return;

            CurrentMapQuery = Uri.EscapeDataString(AddressQueryRaw);
        }

        #endregion

        #region HouseSorce items
        // Entidade da fonte do anuncio
        public HouseSource HouseSource { get; set; } = new HouseSource();

        // Ref ao MudAutoComplete
        public MudAutocomplete<AutocompleteItem<HouseSource>>? HouseSourceRef { get; set; }
        // Texto que o usuário escreve no MudAutocomplete
        public string HouseSourceText { get; set; } = string.Empty;
        // Item que o usuário seleciona no MudAutocomplete
        public AutocompleteItem<HouseSource>? SelectedHouseSourceItem { get; set; }

        // Propriedade usada para impedir exceção no bind-value do MudTextField do nome da empresa quando o SelectedHouseSourceItem é null
        public string HouseSourceName
        {
            get => HasHouseSourceSelected ? HouseSource.Name : string.Empty;
            set
            {
                if (IsCreatingHouseSource)
                    HouseSource.Name = value;
            }
        }

        // Propriedade usada para impedir exceção no bind-value do MudTextField da Url da empresa quando o SelectedHouseSourceItem é null 
        public string HouseSourceUrl
        {
            get => HasHouseSourceSelected ? HouseSource.BaseUrl ?? string.Empty : string.Empty;
            set
            {
                if (IsCreatingHouseSource)
                    HouseSource.BaseUrl = value;
            }
        }

        // Propriedade usada para impedir exceção no bind-value do MudTextField da descrição da empresa quando o SelectedHouseSourceItem é null 
        public string HouseSourceDescription
        {
            get => HasHouseSourceSelected ? HouseSource.Description ?? string.Empty : string.Empty;
            set
            {
                if (IsCreatingHouseSource)
                    HouseSource.Description = value;
            }
        }

        // Propriedade usada para saber se a HouseSource selecionada é nova e, portanto, deve ter seus dados preenchidos
        public bool IsCreatingHouseSource =>
            SelectedHouseSourceItem?.IsCreate == true;

        // Flag para saber se tem algum HouseSource no MudAutocomplete selecionado
        public bool HasHouseSourceSelected =>
            SelectedHouseSourceItem is not null;

        // Flag para saber se tem um HouseSource selecionado e se ele já existe (já tem os dados preenchidos)
        public bool HasExistingHouseSource =>
            SelectedHouseSourceItem?.Entity is not null
            && !SelectedHouseSourceItem.IsCreate;




        // Método para quando o usuário seleciona um item no MudAutocomplete
        async Task OnHouseSourceSelected(AutocompleteItem<HouseSource>? item)
        {
            SelectedHouseSourceItem = item;
            if (item is null)
            {
                SelectedHouseSourceItem = null;
                HouseSourceText = string.Empty;
                return;
            }

            if (item.IsCreate)
            {
                // Isso criaria o HouseSource antes da hora.
                //HouseSource = item.IsCreate ? await HouseSourceService.GetOrCreateHouseSource(ExtractCreateText(item.Text)) : item.Entity!;
                HouseSource = new HouseSource
                {
                    Name = ExtractCreateText(item.Text)
                };

                HouseSourceText = item.Text;
                return;
            }

            HouseSourceText = HouseSource.Name;
        }

        // Método que busca a cada digitação, plataformas de anúncio de imóveis
        async Task<IEnumerable<AutocompleteItem<HouseSource>>> SearchHouseSource(string value, CancellationToken _)
        {
            var results = await HouseSourceService.SearchHouseSources(value);

            var items = results
                .Select(x => new AutocompleteItem<HouseSource> { Text = x.Name, Entity = x })
                .ToList();

            // Adiciona a opção "Criar x"
            AddCreateOption(items, value);
            return items;
        }

        // Método que adiciona a opção "Criar x"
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

        // Método que remove o "Criar" da opção "Criar x" para extrair o valor criado
        string ExtractCreateText(string text)
            => text.Replace("➕ Criar \"", "").TrimEnd('"');
        #endregion
        #region RealEstateAgency items
        public bool HasRealEstateAgency { get; set; }
        // Entidade que representa a imobiliária
        public RealEstateAgency RealEstateAgency { get; set; }
        // Ref do MudAutocomplete
        public MudAutocomplete<AutocompleteItem<RealEstateAgency>>? RealEstateAgencyRef { get; set; }
        // Texto digitado pelo usuário na busca
        public string RealEstateAgencyText { get; set; } = string.Empty;
        // Item selecionado na busca
        public AutocompleteItem<RealEstateAgency>? SelectedRealEstateAgencyItem { get; set; }

        // Propriedade usada para impedir exceção no bind-value do MudTextField do nome da imobiliária quando o SelectedRealEstateAgencyItem é null
        public string RealEstateAgencyName
        {
            get => HasRealEstateAgencySelected ? RealEstateAgency.Name : string.Empty;
            set
            {
                if (IsCreatingRealEstateAgency)
                    RealEstateAgency.Name = value;
            }
        }

        // Propriedade usada para impedir exceção no bind-value do MudTextField da Url do site da imobiliaria quando o SelectedRealEstateAgencyItem é null 
        public string RealEstateAgencyWebsiteUrl
        {
            get => HasRealEstateAgencySelected ? RealEstateAgency.WebsiteUrl ?? string.Empty : string.Empty;
            set
            {
                if (IsCreatingRealEstateAgency)
                    RealEstateAgency.WebsiteUrl = value;
            }
        }

        // Propriedade usada para impedir exceção no bind-value do MudTextField da Url do Instagram da imobiliaria quando o SelectedRealEstateAgencyItem é null 
        public string RealEstateAgencyInstagramUrl
        {
            get => HasRealEstateAgencySelected ? RealEstateAgency.InstagramUrl ?? string.Empty : string.Empty;
            set
            {
                if (IsCreatingRealEstateAgency)
                    RealEstateAgency.WebsiteUrl = value;
            }
        }

        // Propriedade usada para impedir exceção no bind-value do MudTextField da descrição da imobiliaria quando o SelectedRealEstateAgencyItem é null 
        public string RealEstateAgencyDescription
        {
            get => HasRealEstateAgencySelected ? RealEstateAgency.Description ?? string.Empty : string.Empty;
            set
            {
                if (IsCreatingRealEstateAgency)
                    RealEstateAgency.Description = value;
            }
        }

        // Propriedade usada para saber se a RealEstateAgency selecionada é nova e, portanto, deve ter seus dados preenchidos
        public bool IsCreatingRealEstateAgency =>
            HasRealEstateAgency && SelectedRealEstateAgencyItem?.IsCreate == true;

        // Flag para saber se tem algum RealEstateAgency no MudAutocomplete selecionado
        public bool HasRealEstateAgencySelected =>
            HasRealEstateAgency && SelectedRealEstateAgencyItem is not null;

        // Flag para saber se tem um RealEstateAgency selecionado e se ele já existe (já tem os dados preenchidos)
        public bool HasExistingRealEstateAgency =>
            HasRealEstateAgency &&
            SelectedRealEstateAgencyItem?.Entity is not null
            && !SelectedRealEstateAgencyItem.IsCreate;




        // Método para quando o usuário seleciona um item no MudAutocomplete
        async Task OnRealEstateAgencySelected(AutocompleteItem<RealEstateAgency>? item)
        {
            SelectedRealEstateAgencyItem = item;
            if (item is null)
            {
                SelectedRealEstateAgencyItem = null;
                RealEstateAgencyText = string.Empty;
                return;
            }

            if (item.IsCreate)
            {
                RealEstateAgency = new RealEstateAgency
                {
                    Name = ExtractCreateText(item.Text)
                };

                RealEstateAgencyText = item.Text;
                return;
            }

            RealEstateAgencyText = RealEstateAgency.Name;
        }

        // Método que busca a cada digitação, plataformas de anúncio de imóveis
        async Task<IEnumerable<AutocompleteItem<RealEstateAgency>>> SearchRealEstateAgency(string value, CancellationToken _)
        {
            var results = await RealEstateAgencyService.SearchRealEstateAgency(value);

            var items = results
                .Select(x => new AutocompleteItem<RealEstateAgency> { Text = x.Name, Entity = x })
                .ToList();

            // Adiciona a opção "Criar x"
            AddCreateOption(items, value);
            return items;
        }
        #endregion
    }
}