namespace Place_App.Web.ViewModels.Shared;

public class WorkspaceCardViewModel
{
    public int WorkspaceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? PrimaryImageUrl { get; set; }
    public decimal? AvgRating { get; set; }
    public int? ReviewCount { get; set; }
    public string? CategoryName { get; set; }
    public decimal? MinPrice { get; set; }
    public string? PriceType { get; set; }
    public decimal PricePerHour { get; set; }
    public decimal? PricePerDay { get; set; }
    public decimal? PricePerMonth { get; set; }
    public bool IsFavorite { get; set; }
    public string Status { get; set; } = "Active";
}

