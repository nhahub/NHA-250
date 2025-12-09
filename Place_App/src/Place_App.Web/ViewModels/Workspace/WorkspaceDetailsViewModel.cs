using Place_App.Core.Domain;

namespace Place_App.Web.ViewModels.Workspace;

public class WorkspaceDetailsViewModel
{
    public int WorkspaceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string? PrimaryImageUrl { get; set; }
    public decimal? AvgRating { get; set; }
    public int? ReviewCount { get; set; }
    public string Status { get; set; } = string.Empty;

    // PRICING
    public decimal PricePerHour { get; set; }
    public decimal? PricePerDay { get; set; }
    public decimal? PricePerMonth { get; set; }

    // Related entities
    public string? ListingTypeName { get; set; }
    public string? CategoryName { get; set; }
    public string? PlanTypeName { get; set; }
    
    // Owner info
    public int OwnerId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string OwnerEmail { get; set; } = string.Empty;
    public string OwnerPhone { get; set; } = string.Empty;

    // Images
    public List<WorkspaceImageViewModel> Images { get; set; } = new();

    // Amenities
    public List<AmenityViewModel> Amenities { get; set; } = new();

    // Service Offers & Prices
    public List<ServiceOfferViewModel> ServiceOffers { get; set; } = new();

    // Operating Hours
    public List<WorkspaceHourViewModel> Hours { get; set; } = new();

    // Reviews
    public List<ReviewViewModel> Reviews { get; set; } = new();

    // User state
    public bool IsFavorite { get; set; }
    public bool CanEdit { get; set; }
}

public class WorkspaceImageViewModel
{
    public int WorkspaceImageId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
}

public class AmenityViewModel
{
    public int AmenityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? IconUrl { get; set; }
}

public class ServiceOfferViewModel
{
    public int OfferId { get; set; }
    public string OfferName { get; set; } = string.Empty;
    public string ServiceType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<OfferPriceViewModel> Prices { get; set; } = new();
}

public class OfferPriceViewModel
{
    public int PriceId { get; set; }
    public string PriceType { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int MinPeople { get; set; }
    public int? MaxPeople { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

public class WorkspaceHourViewModel
{
    public int DayOfWeek { get; set; }
    public string DayName { get; set; } = string.Empty;
    public TimeSpan OpenTime { get; set; }
    public TimeSpan CloseTime { get; set; }
}

public class ReviewViewModel
{
    public int ReviewId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime ReviewDate { get; set; }
    public string UserName { get; set; } = string.Empty;
    public bool CanDelete { get; set; }
}

