using MinhaCasaMinhaDivida.Models.Houses;

namespace MinhaCasaMinhaDivida.Interfaces.Services
{
    public interface IRealEstateAgencyService
    {
        #region Search methods
        Task<IEnumerable<RealEstateAgency>> SearchRealEstateAgency(string search);
        Task<RealEstateAgency> GetOrCreateRealEstateAgency(string name);
        Task<RealEstateAgency> GetOrCreateRealEstateAgency(RealEstateAgency entity);
        #endregion
    }
}
