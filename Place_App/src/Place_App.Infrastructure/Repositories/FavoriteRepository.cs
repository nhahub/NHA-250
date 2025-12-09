using Microsoft.EntityFrameworkCore;
using Place_App.Core.Domain;
using Place_App.Core.Interfaces;
using Place_App.Infrastructure.Data;

namespace Place_App.Infrastructure.Repositories;

public class FavoriteRepository : IFavoriteRepository
{
    private readonly ApplicationDbContext _context;

    public FavoriteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Favorite?> GetByIdAsync(int id)
    {
        return await _context.Favorites
            .Include(f => f.Workspace)
            .Include(f => f.User)
            .FirstOrDefaultAsync(f => f.FavoriteId == id);
    }

    public async Task<IEnumerable<Favorite>> GetByUserIdAsync(int userId)
    {
        return await _context.Favorites
            .Include(f => f.Workspace)
                .ThenInclude(w => w.ListingType)
            .Include(f => f.Workspace)
                .ThenInclude(w => w.Category)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();
    }

    public async Task<Favorite?> GetByUserAndWorkspaceAsync(int userId, int workspaceId)
    {
        return await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.WorkspaceId == workspaceId);
    }

    public async Task AddAsync(Favorite favorite)
    {
        await _context.Favorites.AddAsync(favorite);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var favorite = await _context.Favorites.FindAsync(id);
        if (favorite != null)
        {
            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int userId, int workspaceId)
    {
        return await _context.Favorites
            .AnyAsync(f => f.UserId == userId && f.WorkspaceId == workspaceId);
    }
}

