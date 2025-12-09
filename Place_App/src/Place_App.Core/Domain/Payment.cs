namespace Place_App.Core.Domain;

public class Payment
{
    public int PaymentId { get; set; }
    public int BookingId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty; // CreditCard, DebitCard, Cash, Online
    public string TransactionId { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // Pending, Completed, Failed, Refunded

    // Navigation properties
    public Booking Booking { get; set; } = null!;
}

