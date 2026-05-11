using Microsoft.EntityFrameworkCore;
using StarterApp.Database.Models;

namespace StarterApp.Database.Data.Repositories;
public class ItemRepository : IItemRepository
{
    private readonly AppDbContext _context;
    public ItemRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Item>> GetAllAsync()
    {
        return await _context.Items
        .Include(i => i.Owner)
        .ToListAsync();
    }
    public async Task<Item> CreateAsync(Item item)
    {
        _context.Items.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<bool> UpdateAsync(int id, string title, string description, decimal dailyRate)
    {
        var item = await _context.Items.FindAsync(id);
        if (item == null) return false;

        item.Title = title;
        item.Description = description;
        item.Dailyrate = dailyRate;
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<IEnumerable<Item>> GetByOwnerAsync(int ownerId)
    {
        return await _context.Items.Where(i => i.OwnerId == ownerId).ToListAsync();
    }
    public async Task<Item?> GetByIdAsync(int id)
    {
        return await _context.Items.Include(i => i.Owner).FirstOrDefaultAsync(i => i.Id == id);
    }
}