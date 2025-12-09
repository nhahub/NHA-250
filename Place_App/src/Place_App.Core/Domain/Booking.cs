namespace Place_App.Core.Domain;

public class Booking
{
    public int BookingId { get; set; }
    public int UserId { get; set; }
    public int WorkspaceId { get; set; }  // Direct reference to workspace
    public int? PriceId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int NumberOfPeople { get; set; }
    public int TotalHours { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled, Completed
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Workspace Workspace { get; set; } = null!;  // Direct workspace reference
    public OfferPrice? OfferPrice { get; set; }
    public Payment? Payment { get; set; }
}

