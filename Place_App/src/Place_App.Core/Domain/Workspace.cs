namespace Place_App.Core.Domain;

public class Workspace
{
    public int WorkspaceId { get; set; }
    public int OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int? ListingTypeId { get; set; }
    public int? WorkspaceCategoryId { get; set; }
    public int? PlanTypeId { get; set; }
    public int Capacity { get; set; } = 1;
    public string? PrimaryImageUrl { get; set; }
    public decimal? AvgRating { get; set; }
    public int? ReviewCount { get; set; }
    public string Status { get; set; } = "Active"; // Active, Inactive, Pending
    
    // PRICING PROPERTIES
    public decimal PricePerHour { get; set; } = 0;
    public decimal? PricePerDay { get; set; }
    public decimal? PricePerMonth { get; set; }
    
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public User Owner { get; set; } = null!;
    public ListingType? ListingType { get; set; }
    public WorkspaceCategory? Category { get; set; }
    public PlanType? PlanType { get; set; }
    public ICollection<ServiceOffer> ServiceOffers { get; set; } = new List<ServiceOffer>();
    public ICollection<WorkspaceAmenity> WorkspaceAmenities { get; set; } = new List<WorkspaceAmenity>();
    public ICollection<WorkspaceHour> WorkspaceHours { get; set; } = new List<WorkspaceHour>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<WorkspaceImage> Images { get; set; } = new List<WorkspaceImage>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}

