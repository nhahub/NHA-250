namespace Place_App.Web.ViewModels.Owner;

public class OwnerDashboardViewModel
{
    public OwnerStatsViewModel Stats { get; set; } = new();
    public List<OwnerWorkspaceItemViewModel> Workspaces { get; set; } = new();
    public List<OwnerBookingItemViewModel> RecentBookings { get; set; } = new();
}

public class OwnerStatsViewModel
{
    public int TotalWorkspaces { get; set; }
    public int ActiveWorkspaces { get; set; }
    public int TotalBookings { get; set; }
    public int PendingBookings { get; set; }
    public decimal TotalEarnings { get; set; }
    public decimal EarningsThisMonth { get; set; }
    public decimal AvgRating { get; set; }
    public int TotalReviews { get; set; }
}

public class OwnerWorkspaceItemViewModel
{
    public int WorkspaceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? PrimaryImageUrl { get; set; }
    public decimal? AvgRating { get; set; }
    public int? ReviewCount { get; set; }
    public int BookingsCount { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class OwnerBookingItemViewModel
{
    public int BookingId { get; set; }
    public int WorkspaceId { get; set; }
    public string WorkspaceName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
}

