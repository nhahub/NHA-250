using System.ComponentModel.DataAnnotations;

namespace Place_App.Web.ViewModels.Booking;

public class PaymentViewModel
{
    [Required]
    public int BookingId { get; set; }
    
    [Required]
    public decimal Amount { get; set; }
    
    [Required(ErrorMessage = "Payment method is required")]
    [Display(Name = "Payment Method")]
    public string PaymentMethod { get; set; } = "Card";
    
    // For display
    public string WorkspaceName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int TotalHours { get; set; }
    
    // Simulated card info (Stripe test mode)
    [Display(Name = "Card Number")]
    [RegularExpression(@"^\d{16}$", ErrorMessage = "Card number must be 16 digits")]
    public string? CardNumber { get; set; } = "4242424242424242"; // Stripe test card
    
    [Display(Name = "Expiry Month")]
    [Range(1, 12)]
    public int? ExpiryMonth { get; set; } = DateTime.Now.Month;
    
    [Display(Name = "Expiry Year")]
    [Range(2025, 2099)]
    public int? ExpiryYear { get; set; } = DateTime.Now.Year + 1;
    
    [Display(Name = "CVV")]
    [RegularExpression(@"^\d{3,4}$", ErrorMessage = "CVV must be 3 or 4 digits")]
    public string? CVV { get; set; } = "123";
}

