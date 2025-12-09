namespace Place_App.Core.Domain;

public class ListingType
{
    public int ListingTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Navigation properties
    public ICollection<Workspace> Workspaces { get; set; } = new List<Workspace>();
}

