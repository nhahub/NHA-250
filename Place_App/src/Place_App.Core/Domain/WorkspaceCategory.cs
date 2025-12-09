namespace Place_App.Core.Domain;

public class WorkspaceCategory
{
    public int WorkspaceCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? HeroImageUrl { get; set; }
    public bool IsFeatured { get; set; } = false;

    // Navigation properties
    public ICollection<Workspace> Workspaces { get; set; } = new List<Workspace>();
}

