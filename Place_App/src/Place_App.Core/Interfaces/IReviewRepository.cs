using Place_App.Core.Domain;

namespace Place_App.Core.Interfaces;

public interface IReviewRepository
{
    Task<Review?> GetByIdAsync(int id);
    Task<IEnumerable<Review>> GetAllAsync();
    Task<IEnumerable<Review>> GetByWorkspaceIdAsync(int workspaceId);
    Task<IEnumerable<Review>> GetByUserIdAsync(int userId);
    Task AddAsync(Review review);
    Task UpdateAsync(Review review);
    Task DeleteAsync(int id);
}

