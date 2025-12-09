namespace Place_App.Core.Domain;

public class ServiceOffer
{
    public int OfferId { get; set; }
    public int WorkspaceId { get; set; }
    public string OfferName { get; set; } = string.Empty;
    public string ServiceType { get; set; } = string.Empty; // Desk, MeetingRoom, PrivateOffice, EventSpace
    public string? Description { get; set; }

    // Navigation properties
    public Workspace Workspace { get; set; } = null!;
    public ICollection<OfferPrice> OfferPrices { get; set; } = new List<OfferPrice>();
}

