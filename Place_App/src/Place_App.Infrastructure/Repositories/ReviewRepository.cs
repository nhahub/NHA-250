using Microsoft.EntityFrameworkCore;
using Place_App.Core.Domain;
using Place_App.Core.Interfaces;
using Place_App.Infrastructure.Data;

namespace Place_App.Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly ApplicationDbContext _context;

    public ReviewRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Review?> GetByIdAsync(int id)
    {
        return await _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Workspace)
            .FirstOrDefaultAsync(r => r.ReviewId == id);
    }

    public async Task<IEnumerable<Review>> GetAllAsync()
    {
        return await _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Workspace)
            .OrderByDescending(r => r.ReviewDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Review>> GetByWorkspaceIdAsync(int workspaceId)
    {
        return await _context.Reviews
            .Include(r => r.User)
            .Where(r => r.WorkspaceId == workspaceId)
            .OrderByDescending(r => r.ReviewDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Review>> GetByUserIdAsync(int userId)
    {
        return await _context.Reviews
            .Include(r => r.Workspace)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.ReviewDate)
            .ToListAsync();
    }

    public async Task AddAsync(Review review)
    {
        await _context.Reviews.AddAsync(review);
        await _context.SaveChangesAsync();
        
        // Update workspace average rating
        await UpdateWorkspaceRatingAsync(review.WorkspaceId);
    }

    public async Task UpdateAsync(Review review)
    {
        _context.Reviews.Update(review);
        await _context.SaveChangesAsync();
        
        // Update workspace average rating
        await UpdateWorkspaceRatingAsync(review.WorkspaceId);
    }

    public async Task DeleteAsync(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review != null)
        {
            var workspaceId = review.WorkspaceId;
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            
            // Update workspace average rating
            await UpdateWorkspaceRatingAsync(workspaceId);
        }
    }

    private async Task UpdateWorkspaceRatingAsync(int workspaceId)
    {
        var workspace = await _context.Workspaces.FindAsync(workspaceId);
        if (workspace != null)
        {
            var reviews = await _context.Reviews
                .Where(r => r.WorkspaceId == workspaceId)
                .ToListAsync();

            if (reviews.Any())
            {
                workspace.AvgRating = (decimal)reviews.Average(r => r.Rating);
                workspace.ReviewCount = reviews.Count;
            }
            else
            {
                workspace.AvgRating = null;
                workspace.ReviewCount = 0;
            }

            await _context.SaveChangesAsync();
        }
    }
}

