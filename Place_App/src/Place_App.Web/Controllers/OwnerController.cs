using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Place_App.Core.Interfaces;
using Place_App.Web.ViewModels.Owner;
using System.Security.Claims;

namespace Place_App.Web.Controllers;

[Authorize(Roles = "Owner")]
public class OwnerController : Controller
{
    private readonly IWorkspaceRepository _workspaceRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly ILogger<OwnerController> _logger;

    public OwnerController(
        IWorkspaceRepository workspaceRepository,
        IBookingRepository bookingRepository,
        ILogger<OwnerController> logger)
    {
        _workspaceRepository = workspaceRepository;
        _bookingRepository = bookingRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            _logger.LogWarning("Unauthorized dashboard access attempt");
            return Unauthorized();
        }

        try
        {
            // Materialize collections to avoid multiple enumeration
            var workspacesList = (await _workspaceRepository.GetByOwnerIdAsync(userId.Value)).ToList();
            var bookingsList = (await _bookingRepository.GetByOwnerIdAsync(userId.Value)).ToList();

            _logger.LogInformation("Owner {UserId} dashboard loaded with {WorkspaceCount} workspaces and {BookingCount} bookings",
                userId.Value, workspacesList.Count, bookingsList.Count);

            var viewModel = new OwnerDashboardViewModel
            {
                Stats = new OwnerStatsViewModel
                {
                    TotalWorkspaces = workspacesList.Count,
                    ActiveWorkspaces = workspacesList.Count(w => w.Status == "Active"),
                    TotalBookings = bookingsList.Count,
                    PendingBookings = bookingsList.Count(b => b.Status == "Pending"),
                    TotalEarnings = bookingsList.Where(b => b.Status == "Completed").Sum(b => b.TotalPrice),
                    AvgRating = workspacesList.Where(w => w.AvgRating.HasValue).Average(w => w.AvgRating) ?? 0,
                    TotalReviews = workspacesList.Sum(w => w.ReviewCount ?? 0)
                },
                Workspaces = workspacesList.Select(w => new OwnerWorkspaceItemViewModel
                {
                    WorkspaceId = w.WorkspaceId,
                    Name = w.Name,
                    City = w.City,
                    Status = w.Status,
                    PrimaryImageUrl = w.PrimaryImageUrl,
                    AvgRating = w.AvgRating,
                    ReviewCount = w.ReviewCount
                }).ToList(),
                RecentBookings = bookingsList
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(10)
                    .Select(b => new OwnerBookingItemViewModel
                    {
                        BookingId = b.BookingId,
                        WorkspaceId = b.Workspace.WorkspaceId,
                        WorkspaceName = b.Workspace.Name,
                        CustomerName = $"{b.User.FirstName} {b.User.LastName}",
                        StartTime = b.StartTime,
                        EndTime = b.EndTime,
                        TotalPrice = b.TotalPrice,
                        Status = b.Status
                    })
                    .ToList()
            };

            return View(viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading dashboard for owner {UserId}", userId.Value);
            TempData["ErrorMessage"] = "Unable to load dashboard. Please try again later.";
            return RedirectToAction("Index", "Home");
        }
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}

