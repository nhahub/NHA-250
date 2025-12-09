using System.ComponentModel.DataAnnotations;

namespace Place_App.Web.ViewModels.Booking;

public class BookingConfirmationViewModel
{
    public int BookingId { get; set; }
    public string BookingReference { get; set; } = string.Empty;
    
    // Workspace Info
    public int WorkspaceId { get; set; }
    public string WorkspaceName { get; set; } = string.Empty;
    public string WorkspaceAddress { get; set; } = string.Empty;
    public string WorkspaceCity { get; set; } = string.Empty;
    public string? WorkspaceImage { get; set; }
    
    // Booking Details
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int NumberOfPeople { get; set; }
    public int TotalHours { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    
    // Payment Info
    public bool HasPayment { get; set; }
    public string? PaymentStatus { get; set; }
    public decimal? PaymentAmount { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string? PaymentMethod { get; set; }
    
    // Owner Contact
    public string OwnerName { get; set; } = string.Empty;
    public string OwnerEmail { get; set; } = string.Empty;
    public string OwnerPhone { get; set; } = string.Empty;
    
    public DateTime BookedAt { get; set; }
}

