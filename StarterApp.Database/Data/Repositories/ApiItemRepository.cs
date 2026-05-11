using System.Net.Http.Json;
using StarterApp.Database.Models;

namespace StarterApp.Database.Data.Repositories;

///<summary>
///Implements IItemrepository using api instead of local db. Strategy pattern  swapping this 
/// for ItemRepository/local DB version. MauiProgram changes data source without touching Viewmodels.
/// HTTPClient injected as singleton so JWT token is set on logging in and included in all auth requests.
///</summary>

public class ApiItemRepository : IItemRepository
{
    private readonly HttpClient _httpClient;
    public ApiItemRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    ///<summary> API has no my items endpoint so items diltered by owner id client-side
    /// - AI suggested approach </summary>
    public async Task<IEnumerable<Item>> GetByOwnerAsync(int ownerId)
    {
        var all = await GetAllAsync();
        return all.Where(i => i.OwnerId == ownerId);
    }
    ///<summary> api uses camelcaase but local model uses Dailyrate this object handles
    /// mapping in way out. API required isAvailable for PUT requests</summary>
    public async Task<bool> UpdateAsync(int id, string title, string description, decimal dailyRate)
    {
        var response = await _httpClient.PutAsJsonAsync($"items/{id}", new
        {
            title,
            description,
            dailyRate,
            isAvailable = true
        });
        return response.IsSuccessStatusCode;
    }
    ///<summary> Maps api response to local item model and private records used as data 
    /// transfer objects that only exist inside this class so no outside exposure</summary>
    public async Task<IEnumerable<Item>> GetAllAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiItemsResponse>("items");
        return response?.Items.Select(i => new Item
        {
            Id = i.Id,
            Title = i.Title,
            Description = i.Description ?? string.Empty,
            Dailyrate = (decimal)i.DailyRate,
            OwnerId = i.OwnerId,
            Latitude = i.Latitude,
            Longitude = i.Longitude
        }) ?? new List<Item>();
    }
    public async Task<Item?> GetByIdAsync(int id)
    {
        var i = await _httpClient.GetFromJsonAsync<ApiItem>($"items/{id}");
        if (i == null) return null;
        return new Item
        {
            Id = i.Id,
            Title = i.Title,
            Description = i.Description ?? string.Empty,
            Dailyrate = (decimal)i.DailyRate,
            OwnerId = i.OwnerId,
            Latitude = i.Latitude,
            Longitude = i.Longitude

        };
    }
    public async Task<Item> CreateAsync(Item item)
    {
        var response = await _httpClient.PostAsJsonAsync("items", new
        {
            title = item.Title,
            description = item.Description,
            dailyRate = item.Dailyrate,
            categoryId = 1,
            latitude = item.Latitude,
            longitude = item.Longitude
        });
        response.EnsureSuccessStatusCode();
        return item;
    }
    private record ApiItemsResponse(IEnumerable<ApiItem> Items);
    private record ApiItem(int Id, string Title, String? Description, double DailyRate, int OwnerId, double Latitude, double Longitude);
}