using Microsoft.EntityFrameworkCore;
using WarehouseAutomationSystem.DataAccess;
using WarehouseAutomationSystem.Interfaces;
using WarehouseAutomationSystem.Models;

namespace WarehouseAutomationSystem.Repositories
{
    public class ReceiptsRepository : IReceiptsRepository
    {
        private readonly WasDbContext db;

        public ReceiptsRepository(WasDbContext context)
        {
            db = context;
        }

        public async Task<IEnumerable<Receipts>> Get()
        {
            return await db.Receipts
                .Include(r => r.ReceiptDocument)
                .Include(r => r.Resource)
                .Include(r => r.UnitOfMeasure)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> Delete(int id)
        {
            var receiptDocumentId = await db.Receipts
                .Where(r => r.id == id)
                .Select(r => r.ReceiptDocumentId)
                .FirstOrDefaultAsync();

            await db.Receipts
                .Where(r => r.id == id)
                .ExecuteDeleteAsync();

            await db.ReceiptDocument
                .Where(r => r.id == receiptDocumentId)
                .ExecuteDeleteAsync();

            await db.SaveChangesAsync();
            return id;
        }
    }
}
