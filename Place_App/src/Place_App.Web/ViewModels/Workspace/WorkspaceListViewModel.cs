using Place_App.Web.ViewModels.Shared;

namespace Place_App.Web.ViewModels.Workspace;

public class WorkspaceListViewModel
{
    public List<WorkspaceCardViewModel> Workspaces { get; set; } = new();
    public PaginationViewModel Pagination { get; set; } = new();
    public WorkspaceFilterViewModel Filter { get; set; } = new();
    
    // Filter options
    public List<FilterOption> Cities { get; set; } = new();
    public List<FilterOption> ListingTypes { get; set; } = new();
    public List<FilterOption> Categories { get; set; } = new();
    public List<FilterOption> PlanTypes { get; set; } = new();
}

public class FilterOption
{
    public int? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

