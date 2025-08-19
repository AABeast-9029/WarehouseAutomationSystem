using WarehouseAutomationSystem.DataAccess;
using WarehouseAutomationSystem.Models;
using WarehouseAutomationSystem.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace WarehouseAutomationSystem.Repositories
{
    public class ResourcesRepository : IResourcesRepository
    {
        private readonly WasDbContext db;

        public ResourcesRepository(WasDbContext context)
        {
            db = context;
        }

        public async Task<IEnumerable<Resources>> Get()
        {
            return await db.Resources
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Resources>> GetToDelete()
        {
            var resourcesToDelete = await db.Resources
                .AsNoTracking()
                .Where(r => r.IsActive == false)
                .ToListAsync();

            return resourcesToDelete;
        }

        public async Task<int> Add(Resources resource)
        {
            await db.Resources.AddAsync(resource);
            await db.SaveChangesAsync();

            return resource.Id;
        }

        public async Task<int> Edit(int id, string Name)
        {
            await db.Resources
                .Where(r => r.Id == id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(r => r.Name, r => Name));

            return id;
        }

        public async Task<int> Delete(int id)
        {
            await db.Resources
                .Where(r => r.Id == id)
                .ExecuteDeleteAsync();

            return id;
        }
    }
}
