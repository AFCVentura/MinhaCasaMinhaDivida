using Microsoft.EntityFrameworkCore;
using MinhaCasaMinhaDivida.Data;
using MinhaCasaMinhaDivida.Interfaces.Services;
using MinhaCasaMinhaDivida.Models.Houses;

namespace MinhaCasaMinhaDivida.Services
{
    public class HouseSourceService : IHouseSourceService
    {
        private readonly AppDbContext _context;

        public HouseSourceService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<HouseSource>> SearchHouseSources(string search)
        {
            if (string.IsNullOrEmpty(search))
                return Enumerable.Empty<HouseSource>();

            var terms = search
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            IQueryable<HouseSource> query = _context.HouseSources;

            foreach (var term in terms)
            {
                query = query.Where(x =>
                x.Name.Contains(term) ||
                (x.Description ?? "").Contains(term) ||
                (x.BaseUrl ?? "").Contains(term));
            }

            return await query
                .OrderByDescending(x => x.Name)
                .ToListAsync();
        }

        public async Task<HouseSource> GetOrCreateHouseSource(string name)
        {
            var entity = await _context.HouseSources.FirstOrDefaultAsync(x => x.Name == name);

            if (entity is not null)
                return entity;

            entity = new HouseSource { Name = name };
            _context.HouseSources.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task<HouseSource> GetOrCreateHouseSource(HouseSource entity)
        {
            var dbEntity = await _context.HouseSources.FirstOrDefaultAsync(entity => entity.Name == entity.Name);

            if (dbEntity is not null)
                return entity;

            _context.HouseSources.Add(dbEntity);
            await _context.SaveChangesAsync();

            return dbEntity;
        }
    }
}
