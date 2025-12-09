using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Place_App.Core.Domain;
using Place_App.Core.Interfaces;
using Place_App.Web.ViewModels.Shared;
using System.Security.Claims;

namespace Place_App.Web.Controllers;

[Authorize]
public class FavoritesController : Controller
{
    private readonly IFavoriteRepository _favoriteRepository;
    private readonly IWorkspaceRepository _workspaceRepository;
    private readonly ILogger<FavoritesController> _logger;

    public FavoritesController(
        IFavoriteRepository favoriteRepository,
        IWorkspaceRepository workspaceRepository,
        ILogger<FavoritesController> logger)
    {
        _favoriteRepository = favoriteRepository;
        _workspaceRepository = workspaceRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var favorites = await _favoriteRepository.GetByUserIdAsync(userId.Value);

        var viewModel = new FavoritesListViewModel
        {
            Workspaces = favorites.Select(f => new WorkspaceCardViewModel
            {
                WorkspaceId = f.WorkspaceId,
                Name = f.Workspace.Name,
                City = f.Workspace.City,
                PrimaryImageUrl = f.Workspace.PrimaryImageUrl,
                AvgRating = f.Workspace.AvgRating,
                ReviewCount = f.Workspace.ReviewCount,
                CategoryName = f.Workspace.Category?.Name,
                IsFavorite = true
            }).ToList()
        };

        return View(viewModel);
    }

    // PHASE 3: AJAX Toggle Favorite
    [HttpPost]
    public async Task<IActionResult> Toggle(int workspaceId)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Json(new { success = false, message = "Not authenticated" });
        }

        try
        {
            var existing = await _favoriteRepository.GetByUserAndWorkspaceAsync(userId.Value, workspaceId);

            if (existing != null)
            {
                // Remove favorite
                await _favoriteRepository.DeleteAsync(existing.FavoriteId);
                return Json(new { success = true, isFavorite = false });
            }
            else
            {
                // Add favorite
                var favorite = new Favorite
                {
                    UserId = userId.Value,
                    WorkspaceId = workspaceId,
                    CreatedAt = DateTime.UtcNow
                };
                await _favoriteRepository.AddAsync(favorite);
                return Json(new { success = true, isFavorite = true });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error toggling favorite for workspace {WorkspaceId}", workspaceId);
            return Json(new { success = false, message = "Error updating favorite" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int id)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var favorite = await _favoriteRepository.GetByIdAsync(id);
        if (favorite == null || favorite.UserId != userId.Value)
        {
            return NotFound();
        }

        await _favoriteRepository.DeleteAsync(id);

        TempData["SuccessMessage"] = "Removed from favorites";
        return RedirectToAction(nameof(Index));
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}

public class FavoritesListViewModel
{
    public List<WorkspaceCardViewModel> Workspaces { get; set; } = new();
}

