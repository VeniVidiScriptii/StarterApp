namespace StarterApp.Database.Data.Repositories;
///<summary>
/// repositories must folow this and it allows viewmodels to depend on this interface instead of 
/// specific implementation. This means can swap between API and local db by only changing MauiProgam.cs
/// /</summary>

public interface IRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<T> CreateAsync(T entity);
}