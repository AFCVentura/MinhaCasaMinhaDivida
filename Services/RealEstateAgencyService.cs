using Microsoft.EntityFrameworkCore;
using MinhaCasaMinhaDivida.Data;
using MinhaCasaMinhaDivida.Interfaces.Services;
using MinhaCasaMinhaDivida.Models.Houses;

namespace MinhaCasaMinhaDivida.Services
{
    public class RealEstateAgencyService : IRealEstateAgencyService
    {
        private readonly AppDbContext _context;

        public RealEstateAgencyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RealEstateAgency> GetOrCreateRealEstateAgency(string name)
        {
            var entity = await _context.RealEstateAgencies.FirstOrDefaultAsync(x => x.Name == name);

            if (entity is not null)
                return entity;

            entity = new RealEstateAgency { Name = name };
            _context.RealEstateAgencies.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task<RealEstateAgency> GetOrCreateRealEstateAgency(RealEstateAgency entity)
        {
            var dbEntity = await _context.RealEstateAgencies.FirstOrDefaultAsync(entity => entity.Name == entity.Name);

            if (dbEntity is not null)
                return entity;

            _context.RealEstateAgencies.Add(dbEntity);
            await _context.SaveChangesAsync();

            return dbEntity;
        }

        public async Task<IEnumerable<RealEstateAgency>> SearchRealEstateAgency(string search)
        {
            if (string.IsNullOrEmpty(search))
                return Enumerable.Empty<RealEstateAgency>();

            var terms = search
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            IQueryable<RealEstateAgency> query = _context.RealEstateAgencies;

            foreach (var term in terms)
            {
                query = query.Where(x =>
                x.Name.Contains(term) ||
                (x.Description ?? "").Contains(term) ||
                (x.WebsiteUrl ?? "").Contains(term) ||
                (x.InstagramUrl ?? "").Contains(term));
            }

            return await query
                .OrderByDescending(x => x.Name)
                .ToListAsync();
        }
    }
}
