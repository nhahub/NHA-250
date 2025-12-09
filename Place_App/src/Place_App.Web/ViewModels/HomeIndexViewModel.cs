using Place_App.Web.ViewModels.Shared;

namespace Place_App.Web.ViewModels;

public class HomeIndexViewModel
{
    public List<WorkspaceCardViewModel> FeaturedWorkspaces { get; set; } = new();
    public List<CategoryViewModel> FeaturedCategories { get; set; } = new();
    public DashboardStatsViewModel Stats { get; set; } = new();
    public SiteSettingsViewModel SiteSettings { get; set; } = new();
}

public class CategoryViewModel
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? HeroImageUrl { get; set; }
    public int WorkspaceCount { get; set; }
}

public class DashboardStatsViewModel
{
    public int TotalWorkspaces { get; set; }
    public int TotalCities { get; set; }
    public int HappyCustomers { get; set; }
}

public class SiteSettingsViewModel
{
    public string? SupportEmail { get; set; }
    public string? InfoEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? FacebookUrl { get; set; }
    public string? TwitterUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? InstagramUrl { get; set; }
}

