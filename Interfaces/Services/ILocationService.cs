using MinhaCasaMinhaDivida.Dtos.Locations;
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
    }
}
