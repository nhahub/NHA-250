namespace Place_App.Core.Domain;

public class OfferPrice
{
    public int PriceId { get; set; }
    public int OfferId { get; set; }
    public string PriceType { get; set; } = string.Empty; // Hourly, Daily, Weekly, Monthly
    public decimal Amount { get; set; }
    public int MinPeople { get; set; } = 1;
    public int? MaxPeople { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ServiceOffer ServiceOffer { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

