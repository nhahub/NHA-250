namespace Place_App.Core.DTOs;

public class WorkspaceFilterDto
{
    public string? City { get; set; }
    public int? ListingTypeId { get; set; }
    public int? CategoryId { get; set; }
    public int? PlanTypeId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinCapacity { get; set; }
    public string? SearchTerm { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

