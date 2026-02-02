using MinhaCasaMinhaDivida.Models.Houses;

namespace MinhaCasaMinhaDivida.Interfaces.Services
{
    public interface IHouseSourceService
    {
        #region Search methods
        Task<IEnumerable<HouseSource>> SearchHouseSources(string search);
        Task<HouseSource> GetOrCreateHouseSource(string name);
        Task<HouseSource> GetOrCreateHouseSource(HouseSource entity);
        #endregion
    }
}
