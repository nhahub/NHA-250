using Place_App.Core.Domain;

namespace Place_App.Core.Interfaces;

public interface IFavoriteRepository
{
    Task<Favorite?> GetByIdAsync(int id);
    Task<IEnumerable<Favorite>> GetByUserIdAsync(int userId);
    Task<Favorite?> GetByUserAndWorkspaceAsync(int userId, int workspaceId);
    Task AddAsync(Favorite favorite);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int userId, int workspaceId);
}

