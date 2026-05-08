using System.Security.Cryptography.X509Certificates;
using StarterApp.Database.Data.Repositories;
using StarterApp.Database.Models;

namespace StarterApp.Services;
public class ItemService : IItemService
{
    private readonly IItemRepository _itemRepository;
    public ItemService(IItemRepository itemRepository)
    {
        _itemRepository = itemRepository;
    }
    public async Task<Item> CreateItemAsync(Item item)
    {
        return await _itemRepository.CreateAsync(item);
    }
    public async Task<IEnumerable<Item>> GetAllItemsAsync()
    {
        return await _itemRepository.GetAllAsync();
    }
    
}