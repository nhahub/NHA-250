using Place_App.Core.Domain;
using Place_App.Core.DTOs;

namespace Place_App.Core.Interfaces;

public interface IWorkspaceRepository
{
    Task<Workspace?> GetByIdAsync(int id, bool includeRelatedEntities = false);
    Task<IEnumerable<Workspace>> GetAllAsync();
    Task<(IReadOnlyList<Workspace> Items, int TotalCount)> FilterAsync(
        WorkspaceFilterDto filter,
        int page,
        int pageSize,
        string? sortBy = null);
    Task<IEnumerable<Workspace>> GetByOwnerIdAsync(int ownerId);
    Task<IEnumerable<Workspace>> GetByCityAsync(string city);
    Task<IEnumerable<Workspace>> GetFeaturedAsync(int count);
    Task<IEnumerable<ListingType>> GetListingTypesAsync();
    Task<IEnumerable<WorkspaceCategory>> GetCategoriesAsync();
    Task<IEnumerable<WorkspaceCategory>> GetFeaturedCategoriesAsync();
    Task<IEnumerable<PlanType>> GetPlanTypesAsync();
    Task<IEnumerable<Amenity>> GetAmenitiesAsync();
    Task<IEnumerable<string>> GetCitiesAsync();
    Task AddAsync(Workspace workspace);
    Task UpdateAsync(Workspace workspace);
    Task DeleteAsync(int id);
    Task<int> GetTotalCountAsync();
    Task<decimal> GetTotalEarningsAsync();
}

