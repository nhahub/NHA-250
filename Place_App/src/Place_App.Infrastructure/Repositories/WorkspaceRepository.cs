using Microsoft.EntityFrameworkCore;
using Place_App.Core.Domain;
using Place_App.Core.DTOs;
using Place_App.Core.Interfaces;
using Place_App.Infrastructure.Data;

namespace Place_App.Infrastructure.Repositories;

public class WorkspaceRepository : IWorkspaceRepository
{
    private readonly ApplicationDbContext _context;

    public WorkspaceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Workspace?> GetByIdAsync(int id, bool includeRelatedEntities = false)
    {
        var query = _context.Workspaces.AsQueryable();

        if (includeRelatedEntities)
        {
            query = query
                .Include(w => w.Owner)
                .Include(w => w.ListingType)
                .Include(w => w.Category)
                .Include(w => w.PlanType)
                .Include(w => w.ServiceOffers)
                    .ThenInclude(so => so.OfferPrices)
                .Include(w => w.WorkspaceAmenities)
                    .ThenInclude(wa => wa.Amenity)
                .Include(w => w.WorkspaceHours)
                .Include(w => w.Images)
                .Include(w => w.Reviews)
                    .ThenInclude(r => r.User);
        }

        return await query.FirstOrDefaultAsync(w => w.WorkspaceId == id);
    }

    public async Task<IEnumerable<Workspace>> GetAllAsync()
    {
        return await _context.Workspaces
            .Include(w => w.Owner)
            .Include(w => w.ListingType)
            .Include(w => w.Category)
            .Include(w => w.PlanType)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();
    }

    public async Task<(IReadOnlyList<Workspace> Items, int TotalCount)> FilterAsync(
        WorkspaceFilterDto filter,
        int page,
        int pageSize,
        string? sortBy = null)
    {
        var query = _context.Workspaces
            .Include(w => w.Owner)
            .Include(w => w.ListingType)
            .Include(w => w.Category)
            .Include(w => w.PlanType)
            .Include(w => w.ServiceOffers)
                .ThenInclude(so => so.OfferPrices)
            .AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(filter.City))
        {
            query = query.Where(w => w.City == filter.City);
        }

        if (filter.ListingTypeId.HasValue)
        {
            query = query.Where(w => w.ListingTypeId == filter.ListingTypeId.Value);
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(w => w.WorkspaceCategoryId == filter.CategoryId.Value);
        }

        if (filter.PlanTypeId.HasValue)
        {
            query = query.Where(w => w.PlanTypeId == filter.PlanTypeId.Value);
        }

        if (filter.MinCapacity.HasValue)
        {
            query = query.Where(w => w.Capacity >= filter.MinCapacity.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            query = query.Where(w =>
                w.Name.Contains(filter.SearchTerm) ||
                (w.Description != null && w.Description.Contains(filter.SearchTerm)) ||
                w.City.Contains(filter.SearchTerm));
        }

        // Apply price filter (check ServiceOffers -> OfferPrices)
        if (filter.MinPrice.HasValue || filter.MaxPrice.HasValue)
        {
            query = query.Where(w => w.ServiceOffers.Any(so =>
                so.OfferPrices.Any(op =>
                    (!filter.MinPrice.HasValue || op.Amount >= filter.MinPrice.Value) &&
                    (!filter.MaxPrice.HasValue || op.Amount <= filter.MaxPrice.Value))));
        }

        var totalCount = await query.CountAsync();

        // Apply sorting
        query = sortBy switch
        {
            "name" => query.OrderBy(w => w.Name),
            "rating" => query.OrderByDescending(w => w.AvgRating),
            "newest" => query.OrderByDescending(w => w.CreatedAt),
            _ => query.OrderByDescending(w => w.CreatedAt)
        };

        // Apply pagination
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<IEnumerable<Workspace>> GetByOwnerIdAsync(int ownerId)
    {
        return await _context.Workspaces
            .Include(w => w.ListingType)
            .Include(w => w.Category)
            .Include(w => w.PlanType)
            .Where(w => w.OwnerId == ownerId)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Workspace>> GetByCityAsync(string city)
    {
        return await _context.Workspaces
            .Include(w => w.ListingType)
            .Include(w => w.Category)
            .Where(w => w.City == city)
            .ToListAsync();
    }

    public async Task<IEnumerable<Workspace>> GetFeaturedAsync(int count)
    {
        return await _context.Workspaces
            .Include(w => w.ListingType)
            .Include(w => w.Category)
            .Where(w => w.Status == "Active")
            .OrderByDescending(w => w.AvgRating)
            .ThenByDescending(w => w.ReviewCount)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<ListingType>> GetListingTypesAsync()
    {
        return await _context.ListingTypes.ToListAsync();
    }

    public async Task<IEnumerable<WorkspaceCategory>> GetCategoriesAsync()
    {
        return await _context.WorkspaceCategories.ToListAsync();
    }

    public async Task<IEnumerable<WorkspaceCategory>> GetFeaturedCategoriesAsync()
    {
        return await _context.WorkspaceCategories
            .Where(c => c.IsFeatured)
            .ToListAsync();
    }

    public async Task<IEnumerable<PlanType>> GetPlanTypesAsync()
    {
        return await _context.PlanTypes.ToListAsync();
    }

    public async Task<IEnumerable<Amenity>> GetAmenitiesAsync()
    {
        return await _context.Amenities.ToListAsync();
    }

    public async Task<IEnumerable<string>> GetCitiesAsync()
    {
        return await _context.Workspaces
            .Select(w => w.City)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
    }

    public async Task AddAsync(Workspace workspace)
    {
        await _context.Workspaces.AddAsync(workspace);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Workspace workspace)
    {
        _context.Workspaces.Update(workspace);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var workspace = await _context.Workspaces.FindAsync(id);
        if (workspace != null)
        {
            _context.Workspaces.Remove(workspace);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _context.Workspaces.CountAsync();
    }

    public async Task<decimal> GetTotalEarningsAsync()
    {
        return await _context.Payments
            .Where(p => p.Status == "Completed")
            .SumAsync(p => p.Amount);
    }
}

