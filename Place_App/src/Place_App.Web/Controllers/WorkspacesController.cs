using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Place_App.Core.DTOs;
using Place_App.Core.Interfaces;
using Place_App.Web.ViewModels.Workspace;
using Place_App.Web.ViewModels.Shared;
using System.Security.Claims;
using Place_App.Core.Domain;

namespace Place_App.Web.Controllers;

public class WorkspacesController : Controller
{
    private readonly IWorkspaceRepository _workspaceRepository;
    private readonly IFavoriteRepository _favoriteRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<WorkspacesController> _logger;

    public WorkspacesController(
        IWorkspaceRepository workspaceRepository,
        IFavoriteRepository favoriteRepository,
        IBookingRepository bookingRepository,
        IWebHostEnvironment environment,
        ILogger<WorkspacesController> logger)
    {
        _workspaceRepository = workspaceRepository;
        _favoriteRepository = favoriteRepository;
        _bookingRepository = bookingRepository;
        _environment = environment;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(WorkspaceFilterViewModel filter)
    {
        var filterDto = new WorkspaceFilterDto
        {
            City = filter.City,
            ListingTypeId = filter.ListingTypeId,
            CategoryId = filter.CategoryId,
            PlanTypeId = filter.PlanTypeId,
            MinPrice = filter.MinPrice,
            MaxPrice = filter.MaxPrice,
            MinCapacity = filter.MinCapacity,
            SearchTerm = filter.SearchTerm,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };

        var (allWorkspaces, _) = await _workspaceRepository.FilterAsync(
            filterDto, filter.PageNumber, filter.PageSize, filter.SortBy);

        // Filter only Active workspaces
        var workspaces = allWorkspaces.Where(w => w.Status == "Active").ToList();
        var totalCount = workspaces.Count;

        var userId = GetCurrentUserId();
        var favoriteWorkspaceIds = new HashSet<int>();
        if (userId.HasValue)
        {
            var favorites = await _favoriteRepository.GetByUserIdAsync(userId.Value);
            favoriteWorkspaceIds = favorites.Select(f => f.WorkspaceId).ToHashSet();
        }

        var viewModel = new WorkspaceListViewModel
        {
            Workspaces = workspaces.Select(w => new WorkspaceCardViewModel
            {
                WorkspaceId = w.WorkspaceId,
                Name = w.Name,
                City = w.City,
                PrimaryImageUrl = w.PrimaryImageUrl,
                AvgRating = w.AvgRating,
                ReviewCount = w.ReviewCount,
                CategoryName = w.Category?.Name,
                MinPrice = w.ServiceOffers.SelectMany(so => so.OfferPrices).Min(p => (decimal?)p.Amount),
                PricePerHour = w.PricePerHour,
                Status = w.Status,
                IsFavorite = favoriteWorkspaceIds.Contains(w.WorkspaceId)
            }).ToList(),
            Pagination = new PaginationViewModel
            {
                CurrentPage = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize),
                Controller = "Workspaces",
                Action = "Index"
            },
            Filter = filter,
            Cities = (await _workspaceRepository.GetCitiesAsync())
                .Select(c => new FilterOption { Value = c, Name = c }).ToList(),
            ListingTypes = (await _workspaceRepository.GetListingTypesAsync())
                .Select(lt => new FilterOption { Id = lt.ListingTypeId, Name = lt.Name }).ToList(),
            Categories = (await _workspaceRepository.GetCategoriesAsync())
                .Select(cat => new FilterOption { Id = cat.WorkspaceCategoryId, Name = cat.Name }).ToList(),
            PlanTypes = (await _workspaceRepository.GetPlanTypesAsync())
                .Select(pt => new FilterOption { Id = pt.PlanTypeId, Name = pt.Name }).ToList()
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var workspace = await _workspaceRepository.GetByIdAsync(id, includeRelatedEntities: true);
        
        if (workspace == null)
        {
            return NotFound();
        }

        var userId = GetCurrentUserId();
        var isFavorite = false;
        var canEdit = false;

        if (userId.HasValue)
        {
            isFavorite = await _favoriteRepository.ExistsAsync(userId.Value, id);
            canEdit = workspace.OwnerId == userId.Value || User.IsInRole("Admin");
        }

        var viewModel = new WorkspaceDetailsViewModel
        {
            WorkspaceId = workspace.WorkspaceId,
            Name = workspace.Name,
            Description = workspace.Description,
            Address = workspace.Address,
            City = workspace.City,
            Capacity = workspace.Capacity,
            PrimaryImageUrl = workspace.PrimaryImageUrl,
            AvgRating = workspace.AvgRating,
            ReviewCount = workspace.ReviewCount,
            Status = workspace.Status,
            PricePerHour = workspace.PricePerHour,
            PricePerDay = workspace.PricePerDay,
            PricePerMonth = workspace.PricePerMonth,
            ListingTypeName = workspace.ListingType?.Name,
            CategoryName = workspace.Category?.Name,
            PlanTypeName = workspace.PlanType?.Name,
            OwnerId = workspace.OwnerId,
            OwnerName = $"{workspace.Owner.FirstName} {workspace.Owner.LastName}",
            OwnerEmail = workspace.Owner.Email,
            OwnerPhone = workspace.Owner.PhoneNumber,
            Images = workspace.Images.Select(img => new WorkspaceImageViewModel
            {
                WorkspaceImageId = img.WorkspaceImageId,
                ImageUrl = img.ImageUrl,
                IsPrimary = img.IsPrimary
            }).ToList(),
            Amenities = workspace.WorkspaceAmenities.Select(wa => new AmenityViewModel
            {
                AmenityId = wa.Amenity.AmenityId,
                Name = wa.Amenity.Name,
                IconUrl = wa.Amenity.IconUrl
            }).ToList(),
            ServiceOffers = workspace.ServiceOffers.Select(so => new ServiceOfferViewModel
            {
                OfferId = so.OfferId,
                OfferName = so.OfferName,
                ServiceType = so.ServiceType,
                Description = so.Description,
                Prices = so.OfferPrices.Where(p => p.IsActive).Select(p => new OfferPriceViewModel
                {
                    PriceId = p.PriceId,
                    PriceType = p.PriceType,
                    Amount = p.Amount,
                    MinPeople = p.MinPeople,
                    MaxPeople = p.MaxPeople,
                    Description = p.Description,
                    IsActive = p.IsActive
                }).ToList()
            }).ToList(),
            Hours = workspace.WorkspaceHours.OrderBy(h => h.DayOfWeek).Select(h => new WorkspaceHourViewModel
            {
                DayOfWeek = h.DayOfWeek,
                DayName = ((DayOfWeek)h.DayOfWeek).ToString(),
                OpenTime = h.OpenTime,
                CloseTime = h.CloseTime
            }).ToList(),
            Reviews = workspace.Reviews.OrderByDescending(r => r.ReviewDate).Select(r => new ReviewViewModel
            {
                ReviewId = r.ReviewId,
                Rating = r.Rating,
                Comment = r.Comment,
                ReviewDate = r.ReviewDate,
                UserName = $"{r.User.FirstName} {r.User.LastName}",
                CanDelete = userId.HasValue && (r.UserId == userId.Value || User.IsInRole("Admin"))
            }).ToList(),
            IsFavorite = isFavorite,
            CanEdit = canEdit
        };

        return View(viewModel);
    }

    [HttpGet]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<IActionResult> Create()
    {
        var viewModel = new CreateWorkspaceViewModel
        {
            ListingTypes = (await _workspaceRepository.GetListingTypesAsync())
                .Select(lt => new FilterOption { Id = lt.ListingTypeId, Name = lt.Name }).ToList(),
            Categories = (await _workspaceRepository.GetCategoriesAsync())
                .Select(c => new FilterOption { Id = c.WorkspaceCategoryId, Name = c.Name }).ToList(),
            PlanTypes = (await _workspaceRepository.GetPlanTypesAsync())
                .Select(pt => new FilterOption { Id = pt.PlanTypeId, Name = pt.Name }).ToList()
        };

        return View(viewModel);
    }

    [HttpPost]
    [Authorize(Roles = "Owner,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateWorkspaceViewModel model, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
        {
            model.ListingTypes = (await _workspaceRepository.GetListingTypesAsync())
                .Select(lt => new FilterOption { Id = lt.ListingTypeId, Name = lt.Name }).ToList();
            model.Categories = (await _workspaceRepository.GetCategoriesAsync())
                .Select(c => new FilterOption { Id = c.WorkspaceCategoryId, Name = c.Name }).ToList();
            model.PlanTypes = (await _workspaceRepository.GetPlanTypesAsync())
                .Select(pt => new FilterOption { Id = pt.PlanTypeId, Name = pt.Name }).ToList();
            return View(model);
        }

        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        // PHASE 3: Handle image upload
        string? imageUrl = model.PrimaryImageUrl;
        if (imageFile != null && imageFile.Length > 0)
        {
            imageUrl = await SaveWorkspaceImageAsync(imageFile);
        }

        var workspace = new Workspace
        {
            OwnerId = userId.Value,
            Name = model.Name,
            Description = model.Description,
            Address = model.Address,
            City = model.City,
            ListingTypeId = model.ListingTypeId,
            WorkspaceCategoryId = model.WorkspaceCategoryId,
            PlanTypeId = model.PlanTypeId,
            Capacity = model.Capacity,
            PrimaryImageUrl = imageUrl,
            PricePerHour = model.PricePerHour,
            PricePerDay = model.PricePerDay,
            PricePerMonth = model.PricePerMonth,
            Status = "Active",
            CreatedAt = DateTime.UtcNow
        };

        await _workspaceRepository.AddAsync(workspace);

        TempData["SuccessMessage"] = "Workspace created successfully!";
        return RedirectToAction(nameof(Details), new { id = workspace.WorkspaceId });
    }

    // PHASE 3: Edit Workspace
    [HttpGet]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var workspace = await _workspaceRepository.GetByIdAsync(id);
        if (workspace == null)
        {
            return NotFound();
        }

        var userId = GetCurrentUserId();
        if (!userId.HasValue || (workspace.OwnerId != userId.Value && !User.IsInRole("Admin")))
        {
            return Forbid();
        }

        var viewModel = new EditWorkspaceViewModel
        {
            WorkspaceId = id,
            Name = workspace.Name,
            Description = workspace.Description,
            Address = workspace.Address,
            City = workspace.City,
            ListingTypeId = workspace.ListingTypeId,
            WorkspaceCategoryId = workspace.WorkspaceCategoryId,
            PlanTypeId = workspace.PlanTypeId,
            Capacity = workspace.Capacity,
            PrimaryImageUrl = workspace.PrimaryImageUrl,
            Status = workspace.Status,
            PricePerHour = workspace.PricePerHour,
            PricePerDay = workspace.PricePerDay,
            PricePerMonth = workspace.PricePerMonth,
            ListingTypes = (await _workspaceRepository.GetListingTypesAsync())
                .Select(lt => new FilterOption { Id = lt.ListingTypeId, Name = lt.Name }).ToList(),
            Categories = (await _workspaceRepository.GetCategoriesAsync())
                .Select(c => new FilterOption { Id = c.WorkspaceCategoryId, Name = c.Name }).ToList(),
            PlanTypes = (await _workspaceRepository.GetPlanTypesAsync())
                .Select(pt => new FilterOption { Id = pt.PlanTypeId, Name = pt.Name }).ToList()
        };

        return View(viewModel);
    }

    [HttpPost]
    [Authorize(Roles = "Owner,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditWorkspaceViewModel model, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
        {
            model.ListingTypes = (await _workspaceRepository.GetListingTypesAsync())
                .Select(lt => new FilterOption { Id = lt.ListingTypeId, Name = lt.Name }).ToList();
            model.Categories = (await _workspaceRepository.GetCategoriesAsync())
                .Select(c => new FilterOption { Id = c.WorkspaceCategoryId, Name = c.Name }).ToList();
            model.PlanTypes = (await _workspaceRepository.GetPlanTypesAsync())
                .Select(pt => new FilterOption { Id = pt.PlanTypeId, Name = pt.Name }).ToList();
            return View(model);
        }

        var workspace = await _workspaceRepository.GetByIdAsync(model.WorkspaceId);
        if (workspace == null)
        {
            return NotFound();
        }

        var userId = GetCurrentUserId();
        if (!userId.HasValue || (workspace.OwnerId != userId.Value && !User.IsInRole("Admin")))
        {
            return Forbid();
        }

        // PHASE 3: Handle new image upload
        if (imageFile != null && imageFile.Length > 0)
        {
            workspace.PrimaryImageUrl = await SaveWorkspaceImageAsync(imageFile);
        }
        else if (!string.IsNullOrEmpty(model.PrimaryImageUrl))
        {
            workspace.PrimaryImageUrl = model.PrimaryImageUrl;
        }

        workspace.Name = model.Name;
        workspace.Description = model.Description;
        workspace.Address = model.Address;
        workspace.City = model.City;
        workspace.ListingTypeId = model.ListingTypeId;
        workspace.WorkspaceCategoryId = model.WorkspaceCategoryId;
        workspace.PlanTypeId = model.PlanTypeId;
        workspace.Capacity = model.Capacity;
        workspace.Status = model.Status;
        workspace.PricePerHour = model.PricePerHour;
        workspace.PricePerDay = model.PricePerDay;
        workspace.PricePerMonth = model.PricePerMonth;

        await _workspaceRepository.UpdateAsync(workspace);

        TempData["SuccessMessage"] = "Workspace updated successfully!";
        return RedirectToAction(nameof(Details), new { id = workspace.WorkspaceId });
    }

    // PHASE 3: Delete Workspace
    [HttpPost]
    [Authorize(Roles = "Owner,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var workspace = await _workspaceRepository.GetByIdAsync(id);
        if (workspace == null)
        {
            return NotFound();
        }

        var userId = GetCurrentUserId();
        if (!userId.HasValue || (workspace.OwnerId != userId.Value && !User.IsInRole("Admin")))
        {
            return Forbid();
        }

        // Check for active bookings
        var workspaceBookings = await _bookingRepository.GetByWorkspaceIdAsync(id);
        var hasActiveBookings = workspaceBookings.Any(b => 
            b.Status == "Pending" || b.Status == "Confirmed");

        if (hasActiveBookings)
        {
            TempData["ErrorMessage"] = "Cannot delete workspace with active bookings. Please cancel or complete all bookings first.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // Soft delete - change status to Inactive
        workspace.Status = "Inactive";
        await _workspaceRepository.UpdateAsync(workspace);

        TempData["SuccessMessage"] = "Workspace deleted successfully";
        
        if (User.IsInRole("Admin"))
        {
            return RedirectToAction("Workspaces", "Admin");
        }
        
        return RedirectToAction("Dashboard", "Owner");
    }
    // PHASE 3.1: Activate Workspace (Undo Delete)
    [HttpPost]
    [Authorize(Roles = "Owner,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        var workspace = await _workspaceRepository.GetByIdAsync(id);
        if (workspace == null)
        {
            return NotFound();
        }

        var userId = GetCurrentUserId();
        if (!userId.HasValue || (workspace.OwnerId != userId.Value && !User.IsInRole("Admin")))
        {
            return Forbid();
        }

        // Reactivate only if currently inactive
        if (workspace.Status != "Inactive")
        {
            TempData["ErrorMessage"] = "Workspace is already active.";
            return RedirectToAction(nameof(Details), new { id });
        }

        workspace.Status = "Active";
        await _workspaceRepository.UpdateAsync(workspace);

        TempData["SuccessMessage"] = "Workspace reactivated successfully.";

        if (User.IsInRole("Admin"))
        {
            return RedirectToAction("Workspaces", "Admin");
        }

        return RedirectToAction("Dashboard", "Owner");
    }

    // PHASE 3: Image Upload Helper
    private async Task<string> SaveWorkspaceImageAsync(IFormFile imageFile)
    {
        var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "workspaces");
        Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = $"{Guid.NewGuid()}_{imageFile.FileName}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await imageFile.CopyToAsync(fileStream);
        }

        return $"/uploads/workspaces/{uniqueFileName}";
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}

