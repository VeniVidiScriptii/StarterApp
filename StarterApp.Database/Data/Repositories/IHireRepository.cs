namespace StarterApp.Database.Data.Repositories;

public interface IHireRepository
{
    Task<bool> CreateHireAsync(int itemId, DateTime startDate, DateTime endDate);
    Task<IEnumerable<HireRecord>> GetIncomingAsync();
    Task<IEnumerable<HireRecord>> GetOutgoingAsync();
}

public record HireRecord(
    int Id,
    int ItemId,
    string ItemTitle,
    string Hirer,
    string Owner,
    string ItemStatus,
    DateTime StartDate,
    DateTime EndDate,
    decimal TotalCost
);

