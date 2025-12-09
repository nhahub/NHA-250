namespace Place_App.Core.Domain;

public class WorkspaceImage
{
    public int WorkspaceImageId { get; set; }
    public int WorkspaceId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPrimary { get; set; } = false;

    // Navigation properties
    public Workspace Workspace { get; set; } = null!;
}

