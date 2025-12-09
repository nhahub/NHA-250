using System.ComponentModel.DataAnnotations;

namespace Place_App.Web.ViewModels.Workspace;

public class EditWorkspaceViewModel
{
    public int WorkspaceId { get; set; }

    [Required(ErrorMessage = "Workspace name is required")]
    [StringLength(100)]
    [Display(Name = "Workspace Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Description")]
    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Address is required")]
    [StringLength(255)]
    [Display(Name = "Street Address")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required")]
    [StringLength(50)]
    [Display(Name = "City")]
    public string City { get; set; } = string.Empty;

    [Display(Name = "Listing Type")]
    public int? ListingTypeId { get; set; }

    [Display(Name = "Category")]
    public int? WorkspaceCategoryId { get; set; }

    [Display(Name = "Plan Type")]
    public int? PlanTypeId { get; set; }

    [Required(ErrorMessage = "Capacity is required")]
    [Range(1, 1000)]
    [Display(Name = "Capacity")]
    public int Capacity { get; set; }

    [Display(Name = "Primary Image URL")]
    [StringLength(500)]
    [Url]
    public string? PrimaryImageUrl { get; set; }

    [Required]
    [Display(Name = "Status")]
    public string Status { get; set; } = "Active";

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

