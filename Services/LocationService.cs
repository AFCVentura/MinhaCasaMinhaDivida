using Microsoft.EntityFrameworkCore;
using MinhaCasaMinhaDivida.Data;
using MinhaCasaMinhaDivida.Helpers.Locations;
using MinhaCasaMinhaDivida.Helpers.Locations.Details;
using MinhaCasaMinhaDivida.Interfaces.Services;
using MinhaCasaMinhaDivida.Models.Locations;

namespace MinhaCasaMinhaDivida.Services
{
    public class LocationService : ILocationService
    {
        private readonly AppDbContext _context;

        public LocationService(AppDbContext context)
        {
            _context = context;
        }

        #region CRUD Methods

        #region Get All Methods
        /// <summary>
        /// Get all Administrative Locations with optional search and sorting.
        /// </summary>
        /// <param name="search"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortAsc"></param>
        /// <returns></returns>
        public async Task<IEnumerable<AdministrativeLocation>> GetAllAsync(
            string? search,
            string? sortColumn,
            bool sortAsc)
        {
            var query = _context.AdministrativeLocations
                .Include(a => a.Country)
                .Include(a => a.State)
                .Include(a => a.City)
                .Include(a => a.CityRegion)
                .Include(a => a.Neighborhood)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(a =>
                    a.Country.Name.Contains(search) ||
                    a.State.Name.Contains(search) ||
                    a.City.Name.Contains(search) ||
                    a.CityRegion.Name.Contains(search) ||
                    a.Neighborhood.Name.Contains(search)
                );
            }

            query = (sortColumn, sortAsc) switch
            {
                ("Country", true) => query.OrderBy(a => a.Country.Name),
                ("Country", false) => query.OrderByDescending(a => a.Country.Name),

                ("State", true) => query.OrderBy(a => a.State.Name),
                ("State", false) => query.OrderByDescending(a => a.State.Name),

                ("City", true) => query.OrderBy(a => a.City.Name),
                ("City", false) => query.OrderByDescending(a => a.City.Name),

                _ => query
                    .OrderBy(a => a.Country.Name)
                    .ThenBy(a => a.State.Name)
                    .ThenBy(a => a.City.Name)
            };

            return await query.ToListAsync();
        }

        /// <summary>
        /// Get all administrative locations within a certain search, this search doesn't need to be exact
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IEnumerable<AdministrativeLocation>> GetAdministrativeLocationsAsync(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return Enumerable.Empty<AdministrativeLocation>();

            var terms = search
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            IQueryable<AdministrativeLocation> query = _context.AdministrativeLocations
                .Include(x => x.Neighborhood)
                .Include(x => x.CityRegion)
                .Include(x => x.City)
                .Include(x => x.State)
                .Include(x => x.Country);

            foreach (var term in terms)
            {
                var t = term;

                query = query.Where(x =>
                    x.Neighborhood.Name.Contains(t) ||
                    x.CityRegion.Name.Contains(t) ||
                    x.City.Name.Contains(t) ||
                    x.State.Name.Contains(t) ||
                    x.State.Code.Contains(t) ||
                    x.Country.Name.Contains(t) ||
                    x.Country.Code.Contains(t)
                );
            }

            return await query
                .OrderBy(x => x.Country.Name)
                .ThenBy(x => x.State.Name)
                .ThenBy(x => x.City.Name)
                .ThenBy(x => x.CityRegion.Name)
                .ThenBy(x => x.Neighborhood.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Get all countries with optional search.
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IEnumerable<Country>> GetCountriesAsync(string search)
            => await _context.Countries
                .Where(c => c.Name.Contains(search))
                .OrderBy(c => c.Name)
                .Take(20)
                .ToListAsync();

        /// <summary>
        /// Get all states for a given country with optional search.
        /// </summary>
        /// <param name="countryId"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IEnumerable<State>> GetStatesAsync(int countryId, string search)
            => await _context.States
                .Where(s => s.CountryId == countryId && s.Name.Contains(search))
                .OrderBy(s => s.Name)
                .Take(20)
                .ToListAsync();

        /// <summary>
        /// Get all cities for a given state with optional search.
        /// </summary>
        /// <param name="stateId"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IEnumerable<City>> GetCitiesAsync(int stateId, string search)
            => await _context.Cities
                .Where(c => c.StateId == stateId && c.Name.Contains(search))
                .OrderBy(c => c.Name)
                .Take(20)
                .ToListAsync();

        /// <summary>
        /// Get all regions for a given city with optional search.
        /// </summary>
        /// <param name="cityId"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IEnumerable<CityRegion>> GetRegionsAsync(int cityId, string search)
             => await _context.CityRegions
                .Where(r => r.CityId == cityId && r.Name.Contains(search))
                .OrderBy(r => r.Name)
                .Take(20)
                .ToListAsync();

        /// <summary>
        /// Get all neighborhoods for a given city region with optional search.
        /// </summary>
        /// <param name="cityRegionId"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IEnumerable<Neighborhood>> GetNeighborhoodsAsync(int cityRegionId, string? search = null)
        {
            var query = _context.Neighborhoods
                .Where(n => n.CityRegionId == cityRegionId);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(n => n.Name.Contains(search));

            return await query
                .OrderBy(n => n.Name)
                .ToListAsync();
        }

        public async Task<Country?> GetCountryByNameAsync(string name)
            => await _context.Countries.FirstOrDefaultAsync(c => c.Name == name);

        public async Task<State?> GetStateByNameAsync(int countryId, string name)
            => await _context.States.FirstOrDefaultAsync(s => s.CountryId == countryId && s.Name == name);

        public async Task<City?> GetCityByNameAsync(int stateId, string name)
            => await _context.Cities.FirstOrDefaultAsync(c => c.StateId == stateId && c.Name == name);


        #endregion

        #region Get By ID Methods
        /// <summary>
        /// Asynchronously retrieves an administrative location by its unique identifier, including related country,
        /// state, city, city region, and neighborhood data.
        /// </summary>
        /// <param name="id">The unique identifier of the administrative location to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the administrative location if
        /// found; otherwise, null.</returns>
        public async Task<AdministrativeLocation?> GetAdministrativeLocationByIdAsync(int id)
        {
            return await _context.AdministrativeLocations
                .Include(a => a.Country)
                .Include(a => a.State)
                .Include(a => a.City)
                .Include(a => a.CityRegion)
                .Include(a => a.Neighborhood)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        /// <summary>
        /// Asynchronously retrieves a country with its associated states by the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the country to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the country with its states if
        /// found; otherwise, null.</returns>
        public async Task<Country?> GetCountryByIdAsync(int id)
        {
            return await _context.Countries
                .Include(c => c.States)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        /// <summary>
        /// Asynchronously retrieves a state by its unique identifier, including its associated country and cities.
        /// </summary>
        /// <param name="id">The unique identifier of the state to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the state if found; otherwise,
        /// null.</returns>
        public async Task<State?> GetStateByIdAsync(int id)
        {
            return await _context.States
                .Include(s => s.Country)
                .Include(s => s.Cities)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        /// <summary>
        /// Asynchronously retrieves a city by its ID, including its state, country, and regions.
        /// </summary>
        /// <param name="id">The unique identifier of the city to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the city if found; otherwise,
        /// null.</returns>
        public async Task<City?> GetCityByIdAsync(int id)
        {
            return await _context.Cities
                .Include(c => c.State)
                .ThenInclude(s => s.Country)
                .Include(c => c.Regions)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        /// <summary>
        /// Asynchronously retrieves a city region by its identifier, including related city, state, country, and
        /// neighborhoods.
        /// </summary>
        /// <param name="id">The unique identifier of the city region to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the city region if found;
        /// otherwise, null.</returns>
        public async Task<CityRegion?> GetCityRegionByIdAsync(int id)
        {
            return await _context.CityRegions
                .Include(r => r.City)
                .ThenInclude(c => c.State)
                .ThenInclude(s => s.Country)
                .Include(r => r.Neighborhoods)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        /// <summary>
        /// Asynchronously retrieves a neighborhood by its ID, including related city region, city, state, and country
        /// data.
        /// </summary>
        /// <param name="id">The unique identifier of the neighborhood to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the neighborhood if found;
        /// otherwise, null.</returns>
        public async Task<Neighborhood?> GetNeighborhoodByIdAsync(int id)
        {
            return await _context.Neighborhoods
                .Include(n => n.CityRegion)
                .ThenInclude(r => r.City)
                .ThenInclude(c => c.State)
                .ThenInclude(s => s.Country)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        /// <summary>
        /// Asynchronously retrieves an address by its unique identifier, including related administrative location
        /// details.
        /// </summary>
        /// <param name="id">The unique identifier of the address to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the address if found; otherwise,
        /// null.</returns>
        public async Task<Address?> GetAddressByIdAsync(int id)
        {
            return await _context.Addresses
                .Include(a => a.AdministrativeLocation)
                    .ThenInclude(al => al.Country)
                .Include(a => a.AdministrativeLocation)
                    .ThenInclude(al => al.State)
                .Include(a => a.AdministrativeLocation)
                    .ThenInclude(al => al.City)
                .Include(a => a.AdministrativeLocation)
                    .ThenInclude(al => al.CityRegion)
                .Include(a => a.AdministrativeLocation)
                    .ThenInclude(al => al.Neighborhood)
                .FirstOrDefaultAsync(a => a.Id == id);
        }
        #endregion

        #region Create Methods
        /// <summary>
        /// Creates a new administrative location based on the provided data transfer object.
        /// </summary>
        /// <param name="dto">The data transfer object containing location details to create.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the specified location already exists.</exception>
        public async Task CreateAsync(CreateLocationDto dto)
        {
            dto.Normalize();

            var country = await GetOrCreateCountry(dto.Country, dto.CountryCode);
            var state = await GetOrCreateState(dto.State, dto.StateCode, country.Id);
            var city = await GetOrCreateCity(dto.City, state.Id);
            var region = await GetOrCreateRegion(dto.CityRegion, city.Id);
            var neighborhood = await GetOrCreateNeighborhood(dto.Neighborhood, region.Id);

            if (await AdministrativeLocationExistsAsync(
                country.Id,
                state.Id,
                city.Id,
                region.Id,
                neighborhood.Id))
                throw new InvalidOperationException("Essa localização já existe.");

            var adminLocation = new AdministrativeLocation
            {
                CountryId = country.Id,
                StateId = state.Id,
                CityId = city.Id,
                CityRegionId = region.Id,
                NeighborhoodId = neighborhood.Id,
                Description = dto.Description
            };

            _context.AdministrativeLocations.Add(adminLocation);
            await _context.SaveChangesAsync();
        }
        #endregion

        #region Update Methods
        /// <summary>
        /// Updates an existing administrative location with new country, state, city, region, neighborhood, and
        /// description values.
        /// </summary>
        /// <param name="adminLocationId">The unique identifier of the administrative location to update.</param>
        /// <param name="countryId">The identifier of the country to associate with the location.</param>
        /// <param name="stateId">The identifier of the state to associate with the location.</param>
        /// <param name="cityId">The identifier of the city to associate with the location.</param>
        /// <param name="cityRegionId">The identifier of the city region to associate with the location.</param>
        /// <param name="neighborhoodId">The identifier of the neighborhood to associate with the location.</param>
        /// <param name="description">The new description for the administrative location.</param>
        /// <returns>A task representing the asynchronous update operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the administrative location is not found or if another location with the same data already exists.</exception>
        public async Task UpdateAdministrativeLocationAsync(
            int adminLocationId,
            int countryId,
            int stateId,
            int cityId,
            int cityRegionId,
            int neighborhoodId,
            string? description)
        {
            var adminLocation = await _context.AdministrativeLocations
                .FirstOrDefaultAsync(a => a.Id == adminLocationId);

            if (adminLocation is null)
                throw new InvalidOperationException("Localização não encontrada.");

            if (await AdministrativeLocationExistsAsync(
                countryId,
                stateId,
                cityId,
                cityRegionId,
                neighborhoodId))
                throw new InvalidOperationException("Já existe outra localização com esses dados.");

            adminLocation.CountryId = countryId;
            adminLocation.StateId = stateId;
            adminLocation.CityId = cityId;
            adminLocation.CityRegionId = cityRegionId;
            adminLocation.NeighborhoodId = neighborhoodId;
            adminLocation.Description = description;

            await _context.SaveChangesAsync();
        }
        #endregion

        #region Delete Methods
        /// <summary>
        /// Asynchronously deletes an administrative location with the specified identifier.
        /// </summary>
        /// <param name="id">The identifier of the administrative location to delete.</param>
        /// <returns>A task that represents the asynchronous delete operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the administrative location with the specified identifier is not found.</exception>
        public async Task DeleteAdministrativeLocationAsync(int id)
        {
            var adminLocation = await _context.AdministrativeLocations
                .FirstOrDefaultAsync(a => a.Id == id);

            if (adminLocation is null)
                throw new InvalidOperationException("Localização não encontrada.");

            _context.AdministrativeLocations.Remove(adminLocation);
            await _context.SaveChangesAsync();
        }
        #endregion
        #endregion

        #region "Exists" Methods

        /// <summary>
        /// Determines whether an administrative location exists with the specified country, state, city, city region,
        /// and neighborhood IDs.
        /// </summary>
        /// <param name="countryId">The ID of the country.</param>
        /// <param name="stateId">The ID of the state.</param>
        /// <param name="cityId">The ID of the city.</param>
        /// <param name="cityRegionId">The ID of the city region.</param>
        /// <param name="neighborhoodId">The ID of the neighborhood.</param>
        /// <returns>True if the administrative location exists; otherwise, false.</returns>
        public async Task<bool> AdministrativeLocationExistsAsync(
            int countryId,
            int stateId,
            int cityId,
            int cityRegionId,
            int neighborhoodId)
        {
            return await _context.AdministrativeLocations.AnyAsync(a =>
                a.CountryId == countryId &&
                a.StateId == stateId &&
                a.CityId == cityId &&
                a.CityRegionId == cityRegionId &&
                a.NeighborhoodId == neighborhoodId);
        }

        public async Task<bool> AdministrativeLocationExistsAsync(
            int cityRegionId,
            string neighborhoodName,
            int? ignoreAdministrativeLocationId = null)
        {
            neighborhoodName = neighborhoodName.Trim();

            return await _context.AdministrativeLocations.AnyAsync(al =>
                al.CityRegionId == cityRegionId &&
                al.Neighborhood.Name == neighborhoodName &&
                (ignoreAdministrativeLocationId == null || al.Id != ignoreAdministrativeLocationId));
        }

        /// <summary>
        /// Asynchronously determines whether a neighborhood with the specified name exists in the given city region,
        /// optionally excluding a neighborhood by its ID.
        /// </summary>
        /// <param name="cityRegionId">The ID of the city region to search within.</param>
        /// <param name="neighborhoodName">The name of the neighborhood to check for existence.</param>
        /// <param name="ignoreId">An optional neighborhood ID to exclude from the search.</param>
        /// <returns>True if a matching neighborhood exists; otherwise, false.</returns>
        public async Task<bool> NeighborhoodExistsAsync(
            int cityRegionId,
            string neighborhoodName,
            int? ignoreId = null)
        {
            neighborhoodName = neighborhoodName.Trim();

            return await _context.Neighborhoods.AnyAsync(n =>
                n.CityRegionId == cityRegionId &&
                n.Name == neighborhoodName &&
                (ignoreId == null || n.Id != ignoreId));
        }

        /// <summary>
        /// Asynchronously determines whether a neighborhood with the specified name exists within the given country,
        /// state, city, and city region.
        /// </summary>
        /// <param name="countryId">The ID of the country.</param>
        /// <param name="stateId">The ID of the state.</param>
        /// <param name="cityId">The ID of the city.</param>
        /// <param name="cityRegionId">The ID of the city region.</param>
        /// <param name="neighborhoodName">The name of the neighborhood to check.</param>
        /// <returns>True if the neighborhood exists; otherwise, false.</returns>
        public async Task<bool> NeighborhoodExistsAsync(
            int countryId,
            int stateId,
            int cityId,
            int regionId,
            string neighborhood)
        {
            return await _context.Neighborhoods
                .AnyAsync(n =>
                    n.Name == neighborhood &&
                    n.CityRegionId == regionId);
        }

        #endregion

        #region Public GetOrCreate (UI-safe)

        public async Task<Country> GetOrCreateCountryAsync(string name)
        {
            name = name.Trim();

            var entity = await _context.Countries
                .FirstOrDefaultAsync(c => c.Name == name);

            if (entity != null) return entity;

            entity = new Country { Name = name };
            _context.Countries.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task<State> GetOrCreateStateAsync(int countryId, string name)
        {
            name = name.Trim();

            var entity = await _context.States
                .FirstOrDefaultAsync(s => s.Name == name && s.CountryId == countryId);

            if (entity != null) return entity;

            entity = new State
            {
                Name = name,
                CountryId = countryId
            };

            _context.States.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task<City> GetOrCreateCityAsync(int stateId, string name)
        {
            name = name.Trim();

            var entity = await _context.Cities
                .FirstOrDefaultAsync(c => c.Name == name && c.StateId == stateId);

            if (entity != null) return entity;

            entity = new City
            {
                Name = name,
                StateId = stateId
            };

            _context.Cities.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }
        public async Task<CityRegion> GetOrCreateRegionAsync(int cityId, string name)
        {
            name = name.Trim();

            var entity = await _context.CityRegions
                .FirstOrDefaultAsync(c => c.Name == name && c.CityId == cityId);

            if (entity != null) return entity;

            entity = new CityRegion
            {
                Name = name,
                CityId = cityId
            };

            _context.CityRegions.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task<Neighborhood> GetOrCreateNeighborhoodAsync(int regionId, string name)
        {
            name = name.Trim();
            var entity = await _context.Neighborhoods
                .FirstOrDefaultAsync(c => c.Name == name && c.CityRegionId == regionId);
            if (entity != null) return entity;
            entity = new Neighborhood
            {
                Name = name,
                CityRegionId = regionId
            };
            _context.Neighborhoods.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        #endregion

        #region "Get or Create" Helper Methods
        /// <summary>
        /// Retrieves an existing country by name or creates a new one with the specified name and code.
        /// </summary>
        /// <param name="name">The name of the country to retrieve or create.</param>
        /// <param name="code">The code of the country to create if it does not exist.</param>
        /// <returns>A task that represents the asynchronous operation, containing the retrieved or newly created Country entity.</returns>
        private async Task<Country> GetOrCreateCountry(string name, string code)
        {
            var entity = await _context.Countries
                .FirstOrDefaultAsync(c => c.Name == name);

            if (entity != null) return entity;

            entity = new Country { Name = name, Code = code };
            _context.Countries.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        /// <summary>
        /// Retrieves an existing state by name and country ID or creates a new one if it does not exist.
        /// </summary>
        /// <param name="name">The name of the state.</param>
        /// <param name="code">The code of the state.</param>
        /// <param name="countryId">The identifier of the country.</param>
        /// <returns>A task that represents the asynchronous operation, containing the retrieved or newly created state.</returns>
        private async Task<State> GetOrCreateState(string name, string code, int countryId)
        {
            var entity = await _context.States
                .FirstOrDefaultAsync(s => s.Name == name && s.CountryId == countryId);

            if (entity != null) return entity;

            entity = new State
            {
                Name = name,
                Code = code,
                CountryId = countryId
            };

            _context.States.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }
        
        /// <summary>
        /// Retrieves an existing city by name and state ID, or creates and saves a new city if none exists.
        /// </summary>
        /// <param name="name">The name of the city.</param>
        /// <param name="stateId">The identifier of the state.</param>
        /// <returns>A task that represents the asynchronous operation, containing the existing or newly created city.</returns>
        private async Task<City> GetOrCreateCity(string name, int stateId)
        {
            var entity = await _context.Cities
                .FirstOrDefaultAsync(c => c.Name == name && c.StateId == stateId);

            if (entity != null) return entity;

            entity = new City { Name = name, StateId = stateId };
            _context.Cities.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        /// <summary>
        /// Retrieves an existing city region by name and city ID, or creates a new one if it does not exist.
        /// </summary>
        /// <param name="name">The name of the city region.</param>
        /// <param name="cityId">The identifier of the city.</param>
        /// <returns>A task that represents the asynchronous operation, containing the found or newly created CityRegion.</returns>
        private async Task<CityRegion> GetOrCreateRegion(string name, int cityId)
        {
            var entity = await _context.CityRegions
                .FirstOrDefaultAsync(r => r.Name == name && r.CityId == cityId);

            if (entity != null) return entity;

            entity = new CityRegion { Name = name, CityId = cityId };
            _context.CityRegions.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        /// <summary>
        /// Retrieves an existing neighborhood by name and region ID, or creates a new one if it does not exist.
        /// </summary>
        /// <param name="name">The name of the neighborhood.</param>
        /// <param name="regionId">The identifier of the city region.</param>
        /// <returns>A task that represents the asynchronous operation, containing the neighborhood entity.</returns>
        private async Task<Neighborhood> GetOrCreateNeighborhood(string name, int regionId)
        {
            var entity = await _context.Neighborhoods
                .FirstOrDefaultAsync(n => n.Name == name && n.CityRegionId == regionId);

            if (entity != null) return entity;

            entity = new Neighborhood { Name = name, CityRegionId = regionId };
            _context.Neighborhoods.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }
        #endregion

        #region Details Childrens Methods

        public async Task<IReadOnlyList<LocationCardModel>> GenerateCards(int locationId, LocationTypes locationType)
        {
            switch (locationType)
            {
                case LocationTypes.countries:
                    return await GenerateStateCards(locationId, locationType);
                case LocationTypes.states:
                    return await GenerateCitiesCards(locationId, locationType);
                case LocationTypes.cities:
                    return await GenerateRegionsCards(locationId, locationType);
                case LocationTypes.regions:
                    return await GenerateNeighborhoodsCards(locationId, locationType);
                case LocationTypes.neighborhoods:
                    return new List<LocationCardModel>();
                default:
                    return new List<LocationCardModel>();
            }
        }

        // Gera os cards de estados de um país
        private async Task<IReadOnlyList<LocationCardModel>> GenerateStateCards(int countryId, LocationTypes locationType)
        {

            var states =                 
                await _context
                .States
                .Where(x => x.CountryId == countryId)
                .Include(x => x.Cities)
                .ThenInclude(x => x.Regions)
                .ThenInclude(x => x.Neighborhoods)
                .ToListAsync();

            // Lista de cards de estados de um país
            var countryStatesCardModels = new List<LocationCardModel>();

            // mapeia um card para cada estado e dentro de cada card, links dentro de links para cidades, regiões e bairros.
            foreach (var state in states)
            {
                // card do estado
                var stateCardModel = new LocationCardModel(state.Name, LocationTypes.states, state.Id, new List<LocationLinkModel>());

                foreach (var city in state.Cities)
                {
                    var cityLinkModel = new LocationLinkModel(city.Id, LocationTypes.cities, city.Name);
                    foreach (var region in city.Regions)
                    {
                        var regionLinkModel = new LocationLinkModel(region.Id, LocationTypes.regions, region.Name);
                        foreach (var neighborhood in region.Neighborhoods)
                        {
                            var neighborhoodLinkModel = new LocationLinkModel(neighborhood.Id, LocationTypes.neighborhoods, neighborhood.Name);
                            regionLinkModel.Children.Add(neighborhoodLinkModel);
                        }
                        cityLinkModel.Children.Add(regionLinkModel);
                    }
                    stateCardModel.Links.Add(cityLinkModel);
                }
                countryStatesCardModels.Add(stateCardModel);
            }

            return countryStatesCardModels;
        }
        // Gera os cards de cidades de um estado
        private async Task<IReadOnlyList<LocationCardModel>> GenerateCitiesCards(int stateId, LocationTypes locationType)
        {
            var cities =
                await _context
                .Cities
                .Where(x => x.StateId == stateId)
                .Include(x => x.Regions)
                .ThenInclude(x => x.Neighborhoods)
                .ToListAsync();

            // Lista de cards de cidades de um estado
            var stateCitiesCardModels = new List<LocationCardModel>();

            // mapeia um card para cada cidade e dentro de cada card, links dentro de links para regiões e bairros.
            foreach (var city in cities)
            {
                // card da cidade
                var cityCardModel = new LocationCardModel(city.Name, LocationTypes.cities, city.Id, new List<LocationLinkModel>());

                foreach (var region in city.Regions)
                {
                    var regionLinkModel = new LocationLinkModel(region.Id, LocationTypes.regions, region.Name);
                    foreach (var neighborhood in region.Neighborhoods)
                    {
                        var neighborhoodLinkModel = new LocationLinkModel(neighborhood.Id, LocationTypes.neighborhoods, neighborhood.Name);
                        regionLinkModel.Children.Add(neighborhoodLinkModel);
                    }
                    cityCardModel.Links.Add(regionLinkModel);
                }
                stateCitiesCardModels.Add(cityCardModel);
            }
            
            return stateCitiesCardModels;
        }

        // Gera os cards de regiões de uma cidade
        private async Task<IReadOnlyList<LocationCardModel>> GenerateRegionsCards(int cityId, LocationTypes locationType)
        {
            var regions =
                await _context
                .CityRegions
                .Where(x => x.CityId == cityId)
                .Include(x => x.Neighborhoods)
                .ToListAsync();

            // Lista de cards de regiões de uma cidade
            var cityRegionsCardModels = new List<LocationCardModel>();

            // mapeia um card para cada região e dentro de cada card, links de bairros.
            foreach (var region in regions)
            {
                // card da região
                var regionCardModel = new LocationCardModel(region.Name, LocationTypes.regions, region.Id, new());

                foreach (var neighborhood in region.Neighborhoods)
                {
                    var neighborhoodLinkModel = new LocationLinkModel(neighborhood.Id, LocationTypes.neighborhoods, neighborhood.Name);
                    regionCardModel.Links.Add(neighborhoodLinkModel);
                }
                cityRegionsCardModels.Add(regionCardModel);
            }            
            return cityRegionsCardModels;
        }
        // Gera os cards de bairros de uma região
        private async Task<IReadOnlyList<LocationCardModel>> GenerateNeighborhoodsCards(int regionId, LocationTypes locationType)
        {
            var neighborhoods =
                await _context
                .Neighborhoods
                .Where(x => x.CityRegionId == regionId)
                .ToListAsync();

            // Lista de cards de bairros de uma região
            var regionNeighborhoodsCardModels = new List<LocationCardModel>();

            // mapeia um card para cada bairro, por enquanto vazio por dentro.
            foreach (var neighborhood in neighborhoods)
            {
                // card do bairro
                var neighborhoodCardModel = new LocationCardModel(neighborhood.Name, LocationTypes.neighborhoods, neighborhood.Id, new());
                regionNeighborhoodsCardModels.Add(neighborhoodCardModel);
            }
            return regionNeighborhoodsCardModels;
        }
        #endregion
    }

}
