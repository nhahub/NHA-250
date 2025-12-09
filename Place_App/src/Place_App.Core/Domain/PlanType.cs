namespace Place_App.Core.Domain;

public class PlanType
{
    public int PlanTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Navigation properties
    public ICollection<Workspace> Workspaces { get; set; } = new List<Workspace>();
}

