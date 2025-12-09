namespace Place_App.Web.ViewModels.Admin;

public class AdminDashboardViewModel
{
    public DashboardStatsViewModel Stats { get; set; } = new();
    public List<RecentActivityViewModel> RecentActivities { get; set; } = new();
}

public class DashboardStatsViewModel
{
    public int TotalUsers { get; set; }
    public int TotalWorkspaces { get; set; }
    public int TotalBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    public int ActiveWorkspaces { get; set; }
    public int PendingBookings { get; set; }
    public int NewUsersThisMonth { get; set; }
    public decimal RevenueThisMonth { get; set; }
}

public class RecentActivityViewModel
{
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? UserName { get; set; }
}

