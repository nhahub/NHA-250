namespace Place_App.Core.Domain;

public class Amenity
{
    public int AmenityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? IconUrl { get; set; }

    // Navigation properties
    public ICollection<WorkspaceAmenity> WorkspaceAmenities { get; set; } = new List<WorkspaceAmenity>();
}

