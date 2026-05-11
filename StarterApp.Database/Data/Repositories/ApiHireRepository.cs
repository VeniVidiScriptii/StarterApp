using System.Net.Http.Json;

namespace StarterApp.Database.Data.Repositories;
///<summary>
/// Implements IHireRepository using API. API uses "rentals" but "hire" locally so
/// repository handles translation so app doesn't need to know the API name. 
/// MapToRecord converts API response to HireRecord type. </summary>

public class ApiHireRepository : IHireRepository
{
    private readonly HttpClient _httpClient;
    public ApiHireRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    ///<summary> API requires dates to be yyy-MM-dd format, this is handles here so ViewModels
    /// doesn't need to know </summary>
    public async Task<bool> CreateHireAsync(int itemId, DateTime startDate, DateTime endDate)
    {
        var response = await _httpClient.PostAsJsonAsync("rentals", new
        {
            itemId,
            startDate = startDate.ToString("yyyy-MM-dd"),
            endDate = endDate.ToString("yyyy-MM-dd")
        });
        return response.IsSuccessStatusCode;
    }

    public async Task<IEnumerable<HireRecord>> GetIncomingAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiHiresResponse>("rentals/incoming");
        return response?.Rentals.Select(MapToRecord) ?? new List<HireRecord>();
    }

    public async Task<IEnumerable<HireRecord>> GetOutgoingAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiHiresResponse>("rentals/outgoing");
        return response?.Rentals.Select(MapToRecord) ?? new List<HireRecord>();
    }
    ///<summary> MapToRecord is privaye helper whch maps API names to this apps naming e.g. 
    /// BorrowerName = Hirer. If API changes this should mean only this method needs 
    /// to be updated.</summary>
    private HireRecord MapToRecord(ApiHire r) => new(
        r.Id,
        r.ItemId,
        r.ItemTitle,
        r.BorrowerName,
        r.OwnerName,
        r.Status,
        DateTime.Parse(r.StartDate),
        DateTime.Parse(r.EndDate),
        (decimal)r.TotalPrice
    );

    private record ApiHiresResponse(IEnumerable<ApiHire> Rentals);
    private record ApiHire(
        int Id,
        int ItemId,
        string ItemTitle,
        string BorrowerName,
        string OwnerName,
        string Status,
        string StartDate,
        string EndDate,
        double TotalPrice
    );
}