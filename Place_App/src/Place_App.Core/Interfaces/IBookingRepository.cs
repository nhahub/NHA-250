using Place_App.Core.Domain;

namespace Place_App.Core.Interfaces;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(int id, bool includeRelatedEntities = false);
    Task<IEnumerable<Booking>> GetAllAsync();
    Task<IEnumerable<Booking>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Booking>> GetByWorkspaceIdAsync(int workspaceId);
    Task<IEnumerable<Booking>> GetByOwnerIdAsync(int ownerId);
    Task<bool> HasConflictAsync(int priceId, DateTime startTime, DateTime endTime, int? excludeBookingId = null);
    Task AddAsync(Booking booking);
    Task UpdateAsync(Booking booking);
    Task DeleteAsync(int id);
    Task<int> GetTotalCountAsync();
    Task<decimal> GetTotalRevenueAsync();
}

