using Place_App.Web.ViewModels.Shared;
using Place_App.Web.ViewModels.Workspace;

namespace Place_App.Web.ViewModels.Admin;

public class AdminWorkspacesViewModel
{
    public List<WorkspaceCardViewModel> Workspaces { get; set; } = new();
    public PaginationViewModel Pagination { get; set; } = new();
    public WorkspaceFilterViewModel Filter { get; set; } = new();
    public string? StatusFilter { get; set; }
}

