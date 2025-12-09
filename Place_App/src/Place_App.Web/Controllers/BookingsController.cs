using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Place_App.Core.Domain;
using Place_App.Core.Interfaces;
using Place_App.Web.ViewModels.Booking;
using System.Security.Claims;

namespace Place_App.Web.Controllers;

[Authorize]
public class BookingsController : Controller
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IWorkspaceRepository _workspaceRepository;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(
        IBookingRepository bookingRepository,
        IWorkspaceRepository workspaceRepository,
        ILogger<BookingsController> logger)
    {
        _bookingRepository = bookingRepository;
        _workspaceRepository = workspaceRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? statusFilter)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var bookings = await _bookingRepository.GetByUserIdAsync(userId.Value);

        if (!string.IsNullOrEmpty(statusFilter))
        {
            bookings = bookings.Where(b => b.Status == statusFilter);
        }

        var viewModel = new BookingListViewModel
        {
            Bookings = bookings.Select(b => new BookingItemViewModel
            {
                BookingId = b.BookingId,
                WorkspaceId = b.WorkspaceId,
                WorkspaceName = b.Workspace.Name,
                WorkspaceCity = b.Workspace.City,
                WorkspaceImage = b.Workspace.PrimaryImageUrl,
                StartTime = b.StartTime,
                EndTime = b.EndTime,
                NumberOfPeople = b.NumberOfPeople,
                TotalHours = b.TotalHours,
                TotalPrice = b.TotalPrice,
                Status = b.Status,
                CreatedAt = b.CreatedAt,
                HasPayment = b.Payment != null,
                PaymentStatus = b.Payment?.Status,
                CanCancel = b.Status == "Pending" || b.Status == "Confirmed"
            }).ToList(),
            StatusFilter = statusFilter
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int workspaceId, int? priceId = null)
    {
        // Validate workspace exists and is active
        var workspace = await _workspaceRepository.GetByIdAsync(workspaceId, true);
        if (workspace == null)
        {
            _logger.LogWarning("Workspace {WorkspaceId} not found", workspaceId);
            return NotFound("Workspace not found");
        }

        if (workspace.Status != "Active")
        {
            _logger.LogWarning("Workspace {WorkspaceId} is not active (Status: {Status})", workspaceId, workspace.Status);
            return BadRequest("This workspace is not available for booking");
        }

        CreateBookingViewModel viewModel;

        // If priceId is provided, load ServiceOffer pricing
        if (priceId.HasValue && priceId.Value > 0)
        {
            var offer = workspace.ServiceOffers
                .SelectMany(so => so.OfferPrices)
                .FirstOrDefault(p => p.PriceId == priceId.Value);

            if (offer == null)
            {
                _logger.LogWarning("Offer {PriceId} not found for workspace {WorkspaceId}", priceId.Value, workspaceId);
                return NotFound("Booking option not found");
            }

            if (!offer.IsActive)
            {
                _logger.LogWarning("Offer {PriceId} is not active", priceId.Value);
                return BadRequest("This booking option is no longer available");
            }

            // Validate price is positive
            if (offer.Amount <= 0)
            {
                _logger.LogError("Invalid offer price {Amount} for priceId {PriceId}", offer.Amount, priceId.Value);
                return BadRequest("Invalid pricing for this booking option");
            }

            viewModel = new CreateBookingViewModel
            {
                PriceId = priceId.Value,
                WorkspaceId = workspaceId,
                WorkspaceName = workspace.Name,
                OfferName = offer.ServiceOffer.OfferName,
                PriceType = offer.PriceType,
                PriceAmount = offer.Amount,
                StartTime = DateTime.Now.AddHours(1),
                EndTime = DateTime.Now.AddHours(2),
                NumberOfPeople = offer.MinPeople > 0 ? offer.MinPeople : 1
            };
        }
        else
        {
            // No priceId provided, use workspace default pricing
            if (workspace.PricePerHour <= 0)
            {
                _logger.LogError("Invalid workspace price {Price} for workspaceId {WorkspaceId}", workspace.PricePerHour, workspaceId);
                return BadRequest("Workspace pricing not configured");
            }

            viewModel = new CreateBookingViewModel
            {
                WorkspaceId = workspaceId,
                WorkspaceName = workspace.Name,
                PriceAmount = workspace.PricePerHour,
                PriceType = "Hourly",
                OfferName = "Standard Booking",
                StartTime = DateTime.Now.AddHours(1),
                EndTime = DateTime.Now.AddHours(2),
                NumberOfPeople = 1
            };
        }

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBookingViewModel model)
    {
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid model state for booking creation");
            return View(model);
        }

        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            _logger.LogWarning("User ID not found, cannot create booking");
            return Unauthorized();
        }

        // Validate date/time
        if (model.EndTime <= model.StartTime)
        {
            ModelState.AddModelError(string.Empty, "End time must be after start time");
            _logger.LogWarning("Invalid time range: start={Start}, end={End}", model.StartTime, model.EndTime);
            return View(model);
        }

        // Validate start time is not in the past
        if (model.StartTime < DateTime.Now)
        {
            ModelState.AddModelError(string.Empty, "Booking start time must be in the future");
            _logger.LogWarning("Booking start time is in the past: {StartTime}", model.StartTime);
            return View(model);
        }

        // Load and validate workspace
        var workspace = await _workspaceRepository.GetByIdAsync(model.WorkspaceId, true);
        if (workspace == null)
        {
            _logger.LogWarning("Workspace {WorkspaceId} not found during booking creation", model.WorkspaceId);
            return NotFound("Workspace not found");
        }

        if (workspace.Status != "Active")
        {
            ModelState.AddModelError(string.Empty, "This workspace is no longer available for booking");
            _logger.LogWarning("Workspace {WorkspaceId} is not active (Status: {Status})", model.WorkspaceId, workspace.Status);
            return View(model);
        }

        // Check for conflicts (if PriceId is provided)
        if (model.PriceId.HasValue && model.PriceId.Value > 0)
        {
            var hasConflict = await _bookingRepository.HasConflictAsync(
                model.PriceId.Value, model.StartTime, model.EndTime);

            if (hasConflict)
            {
                ModelState.AddModelError(string.Empty, "This time slot is already booked. Please select a different time.");
                _logger.LogWarning("Time conflict detected for priceId {PriceId} on {StartTime}-{EndTime}", 
                    model.PriceId, model.StartTime, model.EndTime);
                return View(model);
            }
        }

        // Validate pricing
        if (model.PriceAmount <= 0)
        {
            _logger.LogError("Invalid price amount {Price} provided for booking", model.PriceAmount);
            ModelState.AddModelError(string.Empty, "Invalid pricing information");
            return View(model);
        }

        // Calculate hours and total price
        var hours = (int)Math.Ceiling((model.EndTime - model.StartTime).TotalHours);
        if (hours <= 0)
        {
            ModelState.AddModelError(string.Empty, "Booking duration must be at least 1 hour");
            return View(model);
        }

        var pricePerHour = model.PriceAmount > 0 ? model.PriceAmount : workspace.PricePerHour;
        var totalPrice = pricePerHour * hours;

        // Validate total price
        if (totalPrice <= 0)
        {
            _logger.LogError("Invalid total price {Total} calculated for booking (hours={Hours}, rate={Rate})", 
                totalPrice, hours, pricePerHour);
            ModelState.AddModelError(string.Empty, "Invalid booking total");
            return View(model);
        }

        // Create booking
        var booking = new Booking
        {
            UserId = userId.Value,
            WorkspaceId = model.WorkspaceId,
            PriceId = model.PriceId.HasValue && model.PriceId.Value > 0 ? model.PriceId : null,
            StartTime = model.StartTime,
            EndTime = model.EndTime,
            NumberOfPeople = model.NumberOfPeople,
            TotalHours = hours,
            TotalPrice = totalPrice,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        await _bookingRepository.AddAsync(booking);

        _logger.LogInformation("Booking {BookingId} created for user {UserId} on workspace {WorkspaceId}", 
            booking.BookingId, userId.Value, model.WorkspaceId);

        TempData["SuccessMessage"] = "Booking created successfully! Proceeding to payment...";
        
        // Redirect to payment page
        return RedirectToAction(nameof(Payment), new { id = booking.BookingId });
    }

    // PAYMENT SIMULATION
    [HttpGet]
    public async Task<IActionResult> Payment(int id)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            _logger.LogWarning("User ID not found for payment page");
            return Unauthorized();
        }

        var booking = await _bookingRepository.GetByIdAsync(id, includeRelatedEntities: true);
        if (booking == null)
        {
            _logger.LogWarning("Booking {BookingId} not found for payment", id);
            return NotFound("Booking not found");
        }

        if (booking.UserId != userId.Value)
        {
            _logger.LogWarning("User {UserId} attempted to access payment for booking {BookingId} owned by {OwnerId}", 
                userId.Value, id, booking.UserId);
            return Forbid();
        }

        // Check if already paid
        if (booking.Payment != null && booking.Payment.Status == "Completed")
        {
            _logger.LogInformation("Booking {BookingId} already paid, redirecting to confirmation", id);
            return RedirectToAction(nameof(Confirmation), new { id = booking.BookingId });
        }

        // Get workspace name - now we always have it from direct Workspace reference
        string workspaceName = booking.Workspace?.Name ?? "Workspace";

        // Validate payment amount
        if (booking.TotalPrice <= 0)
        {
            _logger.LogError("Invalid booking total price {Price} for booking {BookingId}", booking.TotalPrice, id);
            return BadRequest("Invalid booking amount");
        }

        var viewModel = new PaymentViewModel
        {
            BookingId = booking.BookingId,
            Amount = booking.TotalPrice,
            WorkspaceName = workspaceName,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            TotalHours = booking.TotalHours
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Payment(PaymentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var booking = await _bookingRepository.GetByIdAsync(model.BookingId, includeRelatedEntities: true);
        if (booking == null || booking.UserId != userId.Value)
        {
            return NotFound();
        }

        // SIMULATED PAYMENT PROCESSING (Stripe Test Mode)
        // In production, this would call Stripe API
        await Task.Delay(1500); // Simulate API call delay

        // Create payment record
        var payment = new Payment
        {
            BookingId = booking.BookingId,
            Amount = model.Amount,
            PaymentMethod = model.PaymentMethod,
            PaymentDate = DateTime.UtcNow,
            Status = "Completed", // Simulated success
            TransactionId = $"sim_{Guid.NewGuid().ToString().Substring(0, 8)}", // Simulated transaction ID
            
        };

        // Add payment to booking
        booking.Payment = payment;
        booking.Status = "Confirmed"; // Update booking status after payment
        await _bookingRepository.UpdateAsync(booking);

        _logger.LogInformation("Payment simulation completed for booking {BookingId}", booking.BookingId);

        TempData["SuccessMessage"] = "Payment successful! Your booking is confirmed.";
        return RedirectToAction(nameof(Confirmation), new { id = booking.BookingId });
    }

    // CONFIRMATION PAGE
    [HttpGet]
    public async Task<IActionResult> Confirmation(int id)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            _logger.LogWarning("User ID not found for confirmation page");
            return Unauthorized();
        }

        var booking = await _bookingRepository.GetByIdAsync(id, includeRelatedEntities: true);
        if (booking == null)
        {
            _logger.LogWarning("Booking {BookingId} not found for confirmation", id);
            return NotFound("Booking not found");
        }

        if (booking.UserId != userId.Value)
        {
            _logger.LogWarning("User {UserId} attempted to access confirmation for booking {BookingId} owned by {OwnerId}", 
                userId.Value, id, booking.UserId);
            return Forbid();
        }

        // Workspace is now ALWAYS available via direct reference
        if (booking.Workspace == null)
        {
            _logger.LogError("Workspace not loaded for booking {BookingId}", id);
            return BadRequest("Unable to load booking details");
        }

        var viewModel = new BookingConfirmationViewModel
        {
            BookingId = booking.BookingId,
            BookingReference = $"BK-{booking.BookingId:D6}",
            WorkspaceId = booking.Workspace.WorkspaceId,
            WorkspaceName = booking.Workspace.Name,
            WorkspaceAddress = booking.Workspace.Address,
            WorkspaceCity = booking.Workspace.City,
            WorkspaceImage = booking.Workspace.PrimaryImageUrl,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            NumberOfPeople = booking.NumberOfPeople,
            TotalHours = booking.TotalHours,
            TotalPrice = booking.TotalPrice,
            Status = booking.Status,
            HasPayment = booking.Payment != null,
            PaymentStatus = booking.Payment?.Status,
            PaymentAmount = booking.Payment?.Amount,
            PaymentDate = booking.Payment?.PaymentDate,
            PaymentMethod = booking.Payment?.PaymentMethod,
            OwnerName = $"{booking.Workspace.Owner?.FirstName ?? "Unknown"} {booking.Workspace.Owner?.LastName ?? ""}".Trim(),
            OwnerEmail = booking.Workspace.Owner?.Email ?? "N/A",
            OwnerPhone = booking.Workspace.Owner?.PhoneNumber ?? "N/A",
            BookedAt = booking.CreatedAt
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var booking = await _bookingRepository.GetByIdAsync(id);
        if (booking == null || booking.UserId != userId.Value)
        {
            return NotFound();
        }

        if (booking.Status != "Pending" && booking.Status != "Confirmed")
        {
            TempData["ErrorMessage"] = "Cannot cancel this booking";
            return RedirectToAction(nameof(Index));
        }

        booking.Status = "Cancelled";
        await _bookingRepository.UpdateAsync(booking);

        TempData["SuccessMessage"] = "Booking cancelled successfully";
        return RedirectToAction(nameof(Index));
    }

    // PHASE 3: Calendar Availability Endpoint
    [HttpGet]
    public async Task<IActionResult> GetAvailability(int workspaceId, string start, string end)
    {
        try
        {
            var bookings = await _bookingRepository.GetByWorkspaceIdAsync(workspaceId);
            
            // Filter by date range if provided
            if (DateTime.TryParse(start, out var startDate) && DateTime.TryParse(end, out var endDate))
            {
                bookings = bookings.Where(b => 
                    b.StartTime >= startDate && b.EndTime <= endDate &&
                    (b.Status == "Confirmed" || b.Status == "Pending"));
            }

            // Return in FullCalendar format
            var events = bookings.Select(b => new
            {
                id = b.BookingId,
                title = "Booked",
                start = b.StartTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                end = b.EndTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                color = b.Status == "Confirmed" ? "#b84b57" : "#ffc107"
            });

            return Json(events);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting availability for workspace {WorkspaceId}", workspaceId);
            return Json(new object[0]);
        }
    }

    private int? GetCurrentUserId()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userId, out var id))
        {
            return id;
        }
        return null;
    }
}

