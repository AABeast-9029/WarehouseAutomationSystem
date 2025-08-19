using WarehouseAutomationSystem.Models;

namespace WarehouseAutomationSystem.Interfaces
{
    public interface IUnitsOfMeasureRepository
    {
        Task<int> Add(UnitOfMeasure unit);
        Task<int> Delete(int id);
        Task<int> Edit(int id, string Name);
        Task<IEnumerable<UnitOfMeasure>> Get();
        Task<IEnumerable<UnitOfMeasure>> GetToDelete();
    }
}