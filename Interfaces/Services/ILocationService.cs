using MinhaCasaMinhaDivida.Helpers.Locations;
using MinhaCasaMinhaDivida.Helpers.Locations.Details;
using MinhaCasaMinhaDivida.Models.Locations;

namespace MinhaCasaMinhaDivida.Interfaces.Services
{
    public interface ILocationService
    {
        #region Get All / Autocomplete Methods

        Task<IEnumerable<AdministrativeLocation>> GetAllAsync(
            string? search,
            string? sortColumn,
            bool sortAsc);
        Task<IEnumerable<AdministrativeLocation>> GetAdministrativeLocationsAsync(string search);
        Task<IEnumerable<Country>> GetCountriesAsync(string search);
        Task<IEnumerable<State>> GetStatesAsync(int countryId, string search);
        Task<IEnumerable<City>> GetCitiesAsync(int stateId, string search);
        Task<IEnumerable<CityRegion>> GetRegionsAsync(int cityId, string search);
        Task<IEnumerable<Neighborhood>> GetNeighborhoodsAsync(int cityRegionId, string? search = null);

        Task<Country?> GetCountryByNameAsync(string name);
        Task<State?> GetStateByNameAsync(int countryId, string name);
        Task<City?> GetCityByNameAsync(int stateId, string name);


        #endregion

        #region Get By Id Methods

        Task<AdministrativeLocation?> GetAdministrativeLocationByIdAsync(int id);

        Task<Country?> GetCountryByIdAsync(int id);
        Task<State?> GetStateByIdAsync(int id);
        Task<City?> GetCityByIdAsync(int id);
        Task<CityRegion?> GetCityRegionByIdAsync(int id);
        Task<Neighborhood?> GetNeighborhoodByIdAsync(int id);
        Task<Address?> GetAddressByIdAsync(int id);

        #endregion
        Task<Country> GetOrCreateCountryAsync(string name);
        Task<State> GetOrCreateStateAsync(int countryId, string name);
        Task<City> GetOrCreateCityAsync(int stateId, string name);
        Task<CityRegion> GetOrCreateRegionAsync(int cityId, string name);
        Task<Neighborhood> GetOrCreateNeighborhoodAsync(int regionId, string name);

        #region Create Methods

        Task CreateAsync(CreateLocationDto dto);

        #endregion

        #region Update Methods

        Task UpdateAdministrativeLocationAsync(
            int adminLocationId,
            int countryId,
            int stateId,
            int cityId,
            int cityRegionId,
            int neighborhoodId,
            string? description);

        #endregion

        #region Delete Methods

        Task DeleteAdministrativeLocationAsync(int id);

        #endregion

        #region Exists Methods

        Task<bool> AdministrativeLocationExistsAsync(
            int countryId,
            int stateId,
            int cityId,
            int cityRegionId,
            int neighborhoodId);
        Task<bool> AdministrativeLocationExistsAsync(
            int cityRegionId,
            string neighborhoodName,
            int? ignoreAdministrativeLocationId = null);

        Task<bool> NeighborhoodExistsAsync(
            int cityRegionId,
            string neighborhoodName,
            int? ignoreId = null);

        Task<bool> NeighborhoodExistsAsync(
            int countryId,
            int stateId,
            int cityId,
            int cityRegionId,
            string neighborhoodName);

        #endregion

        #region Details Cards Methods
        /// <summary>
        /// Esse método busca toda a árvore de descendentes de um determinado tipo de localização.
        /// Exemplo: È um país? Busca Todos os estados, bem como suas cidades, as regiões dessas cidades e os bairros dessas regiões.
        /// É um método pesado, mas esse sistema não pretende ter uma base de dados tão grande então não tem problema.
        /// </summary>
        /// <param name="countryId"></param>
        /// <param name="locationType"></param>
        /// <returns></returns>
        Task<IReadOnlyList<LocationCardModel>> GenerateCards(int locationId, LocationTypes locationType);
        #endregion
    }
}
