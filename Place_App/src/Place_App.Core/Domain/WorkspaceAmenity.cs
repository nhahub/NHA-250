namespace Place_App.Core.Domain;

public class WorkspaceAmenity
{
    public int WorkspaceAmenityId { get; set; }
    public int WorkspaceId { get; set; }
    public int AmenityId { get; set; }

    // Navigation properties
    public Workspace Workspace { get; set; } = null!;
    public Amenity Amenity { get; set; } = null!;
}

