namespace Place_App.Web.ViewModels.Shared;

public class PaginationViewModel
{
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public bool HasPrevious => CurrentPage > 1;
    public bool HasNext => CurrentPage < TotalPages;
    
    public string? Controller { get; set; }
    public string? Action { get; set; }
    public object? RouteValues { get; set; }
}

