using WarehouseAutomationSystem.Models;

namespace WarehouseAutomationSystem.Interfaces
{
    public interface IReceiptsRepository
    {
        Task<int> Delete(int id);
        Task<IEnumerable<Receipts>> Get();
    }
}