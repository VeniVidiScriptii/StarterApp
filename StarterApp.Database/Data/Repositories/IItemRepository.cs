using StarterApp.Database.Models;
namespace StarterApp.Database.Data.Repositories;
public interface IItemRepository
{
    Task<Item> CreateAsync(Item item);
    Task<IEnumerable<Item>> GetAllAsync();
    Task<Item?> GetByIdAsync(int id);
}