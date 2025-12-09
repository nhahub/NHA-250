using Place_App.Web.ViewModels.Shared;

namespace Place_App.Web.ViewModels.Booking;

public class BookingListViewModel
{
    public List<BookingItemViewModel> Bookings { get; set; } = new();
    public PaginationViewModel Pagination { get; set; } = new();
    public string? StatusFilter { get; set; }
}

public class BookingItemViewModel
{
    public int BookingId { get; set; }
    public int WorkspaceId { get; set; }
    public string WorkspaceName { get; set; } = string.Empty;
    public string WorkspaceCity { get; set; } = string.Empty;
    public string? WorkspaceImage { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int NumberOfPeople { get; set; }
    public int TotalHours { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool HasPayment { get; set; }
    public string? PaymentStatus { get; set; }
    public bool CanCancel { get; set; }
}

