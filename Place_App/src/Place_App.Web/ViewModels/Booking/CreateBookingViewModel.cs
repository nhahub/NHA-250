using System.ComponentModel.DataAnnotations;

namespace Place_App.Web.ViewModels.Booking;

public class CreateBookingViewModel
{
    // Optional - only set when booking with a specific offer
    public int? PriceId { get; set; }

    [Required(ErrorMessage = "Start time is required")]
    [Display(Name = "Start Date & Time")]
    [DataType(DataType.DateTime)]
    public DateTime StartTime { get; set; } = DateTime.Now.AddHours(1);

    [Required(ErrorMessage = "End time is required")]
    [Display(Name = "End Date & Time")]
    [DataType(DataType.DateTime)]
    public DateTime EndTime { get; set; } = DateTime.Now.AddHours(2);

    [Required(ErrorMessage = "Number of people is required")]
    [Range(1, 1000, ErrorMessage = "Number of people must be between 1 and 1000")]
    [Display(Name = "Number of People")]
    public int NumberOfPeople { get; set; } = 1;

    // Display info (not submitted)
    public string WorkspaceName { get; set; } = string.Empty;
    public string OfferName { get; set; } = string.Empty;
    public string PriceType { get; set; } = string.Empty;
    public decimal PriceAmount { get; set; }
    public int WorkspaceId { get; set; }
    
    // Calculated
    public int TotalHours { get; set; }
    public decimal TotalPrice { get; set; }
}

