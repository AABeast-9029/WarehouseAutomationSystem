using WarehouseAutomationSystem.DataAccess;
using WarehouseAutomationSystem.Models;
using WarehouseAutomationSystem.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace WarehouseAutomationSystem.Repositories
{
    public class UnitsOfMeasureRepository : IUnitsOfMeasureRepository
    {
        private readonly WasDbContext db;

        public UnitsOfMeasureRepository(WasDbContext context)
        {
            db = context;
        }

        public async Task<IEnumerable<UnitOfMeasure>> Get()
        {
            return await db.UnitOfMeasure
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<UnitOfMeasure>> GetToDelete()
        {
            var unitToDelete = await db.UnitOfMeasure
                .AsNoTracking()
                .Where(r => r.IsActive == false)
                .ToListAsync();

            return unitToDelete;
        }

        public async Task<int> Add(UnitOfMeasure unit)
        {
            await db.UnitOfMeasure.AddAsync(unit);
            await db.SaveChangesAsync();

            return unit.Id;
        }

        public async Task<int> Edit(int id, string Name)
        {
            await db.UnitOfMeasure
                .Where(r => r.Id == id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(r => r.Name, r => Name));

            return id;
        }

        public async Task<int> Delete(int id)
        {
            await db.UnitOfMeasure
                .Where(r => r.Id == id)
                .ExecuteDeleteAsync();

            return id;
        }
    }
}
