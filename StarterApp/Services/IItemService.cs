using StarterApp.Database.Models;
namespace StarterApp.Services;
public interface IItemService
{
    Task<Item> CreateItemAsync(Item item);
    Task<IEnumerable<Item>> GetAllItemsAsync();
}