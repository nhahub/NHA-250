namespace Place_App.Core.DTOs;

public class CreateWorkspaceDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int? ListingTypeId { get; set; }
    public int? WorkspaceCategoryId { get; set; }
    public int? PlanTypeId { get; set; }
    public int Capacity { get; set; } = 1;
    public string? PrimaryImageUrl { get; set; }
}

