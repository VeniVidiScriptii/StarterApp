using StarterApp.Database.Models;
namespace StarterApp.Database.Data.Repositories;
public interface IItemRepository : IRepository<Item>
{
    Task<IEnumerable<Item>> GetByOwnerAsync(int ownerId);
    Task<bool> UpdateAsync(int id, string title, string description, decimal dailyRate);
}