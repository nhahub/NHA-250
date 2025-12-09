using System.ComponentModel.DataAnnotations;

namespace Place_App.Web.ViewModels.Workspace;

public class CreateWorkspaceViewModel
{
    [Required(ErrorMessage = "Workspace name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    [Display(Name = "Workspace Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    [Display(Name = "Description")]
    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Address is required")]
    [StringLength(255, ErrorMessage = "Address cannot exceed 255 characters")]
    [Display(Name = "Street Address")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required")]
    [StringLength(50, ErrorMessage = "City cannot exceed 50 characters")]
    [Display(Name = "City")]
    public string City { get; set; } = string.Empty;

    [Display(Name = "Listing Type")]
    public int? ListingTypeId { get; set; }

    [Display(Name = "Category")]
    public int? WorkspaceCategoryId { get; set; }

    [Display(Name = "Plan Type")]
    public int? PlanTypeId { get; set; }

    [Required(ErrorMessage = "Capacity is required")]
    [Range(1, 1000, ErrorMessage = "Capacity must be between 1 and 1000")]
    [Display(Name = "Capacity (number of people)")]
    public int Capacity { get; set; } = 1;

    [Display(Name = "Primary Image URL")]
    [StringLength(500, ErrorMessage = "Image URL cannot exceed 500 characters")]
    [Url(ErrorMessage = "Please enter a valid URL")]
    public string? PrimaryImageUrl { get; set; }

    // PRICING FIELDS
    [Required(ErrorMessage = "Hourly price is required")]
    [Range(0.01, 9999.99, ErrorMessage = "Price must be between $0.01 and $9,999.99")]
    [Display(Name = "Price Per Hour ($)")]
    [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
    public decimal PricePerHour { get; set; } = 0;

    [Range(0, 9999.99, ErrorMessage = "Price must be between $0 and $9,999.99")]
    [Display(Name = "Price Per Day ($) - Optional")]
    [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
    public decimal? PricePerDay { get; set; }

    [Range(0, 99999.99, ErrorMessage = "Price must be between $0 and $99,999.99")]
    [Display(Name = "Price Per Month ($) - Optional")]
    [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
    public decimal? PricePerMonth { get; set; }

    // For dropdowns
    public List<FilterOption> ListingTypes { get; set; } = new();
    public List<FilterOption> Categories { get; set; } = new();
    public List<FilterOption> PlanTypes { get; set; } = new();
}

