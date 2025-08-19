using WarehouseAutomationSystem.Models;

namespace WarehouseAutomationSystem.Interfaces
{
    public interface IResourcesRepository
    {
        Task<int> Delete(int id);
        Task<int> Edit(int id, string Name);
        Task<int> Add(Resources resource);
        Task<IEnumerable<Resources>> Get();
        Task<IEnumerable<Resources>> GetToDelete();
    }
}