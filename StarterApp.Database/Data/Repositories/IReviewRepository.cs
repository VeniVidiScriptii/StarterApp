namespace StarterApp.Database.Data.Repositories;

///<summary>
/// 
///</summary>


public interface IReviewRepository
{
    Task<bool> CreateReviewAsync(int rentalId, int rating, string? comment);
    Task<IEnumerable<ReviewRecord>> GetReviewRecordsAsync(int itemId);
}

public record ReviewRecord(
    int Id,
    int ReviewerId,
    string ReviewerName,
    int Rating,
    string? Comment,
    DateTime CreatedAt
);