using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Place_App.Core.Interfaces;
using Place_App.Web.ViewModels.Admin;
using Place_App.Web.ViewModels.Shared;

namespace Place_App.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly IWorkspaceRepository _workspaceRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly ILogger<AdminController> _logger;

    public AdminController(
        IUserRepository userRepository,
        IWorkspaceRepository workspaceRepository,
        IBookingRepository bookingRepository,
        ILogger<AdminController> logger)
    {
        _userRepository = userRepository;
        _workspaceRepository = workspaceRepository;
        _bookingRepository = bookingRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var totalUsers = await _userRepository.GetTotalCountAsync();
        var totalWorkspaces = await _workspaceRepository.GetTotalCountAsync();
        var totalBookings = await _bookingRepository.GetTotalCountAsync();
        var totalRevenue = await _bookingRepository.GetTotalRevenueAsync();

        var viewModel = new AdminDashboardViewModel
        {
            Stats = new DashboardStatsViewModel
            {
                TotalUsers = totalUsers,
                TotalWorkspaces = totalWorkspaces,
                TotalBookings = totalBookings,
                TotalRevenue = totalRevenue,
                ActiveWorkspaces = totalWorkspaces,
                PendingBookings = 0,
                NewUsersThisMonth = 0,
                RevenueThisMonth = 0
            }
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Users(string? roleFilter, string? searchTerm, int page = 1)
    {
        var users = await _userRepository.GetAllAsync();

        if (!string.IsNullOrEmpty(roleFilter))
        {
            users = users.Where(u => u.Role == roleFilter);
        }

        if (!string.IsNullOrEmpty(searchTerm))
        {
            users = users.Where(u =>
                u.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                u.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        var pageSize = 20;
        var totalCount = users.Count();
        var pagedUsers = users.Skip((page - 1) * pageSize).Take(pageSize);

        var viewModel = new AdminUsersViewModel
        {
            Users = pagedUsers.Select(u => new UserListItemViewModel
            {
                UserId = u.UserId,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Role = u.Role,
                UserType = u.UserType,
                CreatedAt = u.CreatedAt,
                OwnedWorkspacesCount = u.OwnedWorkspaces.Count,
                BookingsCount = u.Bookings.Count
            }).ToList(),
            Pagination = new PaginationViewModel
            {
                CurrentPage = page,
                PageSize = pageSize,
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Controller = "Admin",
                Action = "Users"
            },
            RoleFilter = roleFilter,
            SearchTerm = searchTerm
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Workspaces(int page = 1)
    {
        var allWorkspaces = await _workspaceRepository.GetAllAsync();
        
        var pageSize = 20;
        var totalCount = allWorkspaces.Count();
        var pagedWorkspaces = allWorkspaces.Skip((page - 1) * pageSize).Take(pageSize);

        var viewModel = new AdminWorkspacesViewModel
        {
            Workspaces = pagedWorkspaces.Select(w => new WorkspaceCardViewModel
            {
                WorkspaceId = w.WorkspaceId,
                Name = w.Name,
                City = w.City,
                PrimaryImageUrl = w.PrimaryImageUrl,
                AvgRating = w.AvgRating,
                ReviewCount = w.ReviewCount,
                CategoryName = w.Category?.Name
            }).ToList(),
            Pagination = new PaginationViewModel
            {
                CurrentPage = page,
                PageSize = pageSize,
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Controller = "Admin",
                Action = "Workspaces"
            }
        };

        return View(viewModel);
    }
}

