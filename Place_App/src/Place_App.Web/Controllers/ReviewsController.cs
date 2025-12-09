using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Place_App.Core.Domain;
using Place_App.Core.Interfaces;
using Place_App.Web.ViewModels.Review;
using System.Security.Claims;

namespace Place_App.Web.Controllers;

[Authorize]
public class ReviewsController : Controller
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IWorkspaceRepository _workspaceRepository;
    private readonly ILogger<ReviewsController> _logger;

    public ReviewsController(
        IReviewRepository reviewRepository,
        IWorkspaceRepository workspaceRepository,
        ILogger<ReviewsController> logger)
    {
        _reviewRepository = reviewRepository;
        _workspaceRepository = workspaceRepository;
        _logger = logger;
    }

    // PHASE 3: Submit Review
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateReviewViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Invalid review data";
            return RedirectToAction("Details", "Workspaces", new { id = model.WorkspaceId });
        }

        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var workspace = await _workspaceRepository.GetByIdAsync(model.WorkspaceId);
        if (workspace == null)
        {
            return NotFound();
        }

        // Check if user is the owner
        if (workspace.OwnerId == userId.Value)
        {
            TempData["ErrorMessage"] = "You cannot review your own workspace";
            return RedirectToAction("Details", "Workspaces", new { id = model.WorkspaceId });
        }

        // Check if user already reviewed
        var existingReviews = await _reviewRepository.GetByUserIdAsync(userId.Value);
        if (existingReviews.Any(r => r.WorkspaceId == model.WorkspaceId))
        {
            TempData["ErrorMessage"] = "You have already reviewed this workspace";
            return RedirectToAction("Details", "Workspaces", new { id = model.WorkspaceId });
        }

        var review = new Review
        {
            WorkspaceId = model.WorkspaceId,
            UserId = userId.Value,
            Rating = model.Rating,
            Comment = model.Comment,
            ReviewDate = DateTime.UtcNow
        };

        await _reviewRepository.AddAsync(review);

        TempData["SuccessMessage"] = "Review submitted successfully!";
        return RedirectToAction("Details", "Workspaces", new { id = model.WorkspaceId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int workspaceId)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var review = await _reviewRepository.GetByIdAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        // Only owner of review or admin can delete
        if (review.UserId != userId.Value && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        await _reviewRepository.DeleteAsync(id);

        TempData["SuccessMessage"] = "Review deleted successfully";
        return RedirectToAction("Details", "Workspaces", new { id = workspaceId });
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}

