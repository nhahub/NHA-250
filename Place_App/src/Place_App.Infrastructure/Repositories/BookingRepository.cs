using Microsoft.EntityFrameworkCore;
using Place_App.Core.Domain;
using Place_App.Core.Interfaces;
using Place_App.Infrastructure.Data;

namespace Place_App.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _context;

    public BookingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Booking?> GetByIdAsync(int id, bool includeRelatedEntities = false)
    {
        var query = _context.Bookings.AsQueryable();

        if (includeRelatedEntities)
        {
            query = query
                .Include(b => b.User)
                .Include(b => b.Workspace)
                    .ThenInclude(w => w.Owner)
                .Include(b => b.OfferPrice)
                    .ThenInclude(op => op.ServiceOffer)
                .Include(b => b.Payment);
        }

        return await query.FirstOrDefaultAsync(b => b.BookingId == id);
    }

    public async Task<IEnumerable<Booking>> GetAllAsync()
    {
        return await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Workspace)
            .Include(b => b.OfferPrice)
                .ThenInclude(op => op.ServiceOffer)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Booking>> GetByUserIdAsync(int userId)
    {
        return await _context.Bookings
            .Include(b => b.Workspace)
            .Include(b => b.OfferPrice)
                .ThenInclude(op => op.ServiceOffer)
            .Include(b => b.Payment)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Booking>> GetByWorkspaceIdAsync(int workspaceId)
    {
        return await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Workspace)
            .Include(b => b.OfferPrice)
                .ThenInclude(op => op.ServiceOffer)
            .Include(b => b.Payment)
            .Where(b => b.WorkspaceId == workspaceId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Booking>> GetByOwnerIdAsync(int ownerId)
    {
        return await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Workspace)
                .ThenInclude(w => w.Owner)
            .Include(b => b.OfferPrice)
                .ThenInclude(op => op.ServiceOffer)
            .Include(b => b.Payment)
            .Where(b => b.Workspace.OwnerId == ownerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> HasConflictAsync(int priceId, DateTime startTime, DateTime endTime, int? excludeBookingId = null)
    {
        var query = _context.Bookings
            .Where(b => b.PriceId == priceId &&
                       b.Status != "Cancelled" &&
                       ((b.StartTime < endTime && b.EndTime > startTime)));

        if (excludeBookingId.HasValue)
        {
            query = query.Where(b => b.BookingId != excludeBookingId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task AddAsync(Booking booking)
    {
        await _context.Bookings.AddAsync(booking);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Booking booking)
    {
        _context.Bookings.Update(booking);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking != null)
        {
            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _context.Bookings.CountAsync();
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        return await _context.Bookings
            .Where(b => b.Status == "Completed")
            .SumAsync(b => b.TotalPrice);
    }
}

