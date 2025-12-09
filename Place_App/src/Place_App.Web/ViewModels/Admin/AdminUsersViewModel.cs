using Place_App.Web.ViewModels.Shared;

namespace Place_App.Web.ViewModels.Admin;

public class AdminUsersViewModel
{
    public List<UserListItemViewModel> Users { get; set; } = new();
    public PaginationViewModel Pagination { get; set; } = new();
    public string? RoleFilter { get; set; }
    public string? SearchTerm { get; set; }
}

public class UserListItemViewModel
{
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int OwnedWorkspacesCount { get; set; }
    public int BookingsCount { get; set; }
}

