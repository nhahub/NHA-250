using FluentValidation;
using Place_App.Core.DTOs;

namespace Place_App.Core.Validators;

public class CreateBookingDtoValidator : AbstractValidator<CreateBookingDto>
{
    public CreateBookingDtoValidator()
    {
        RuleFor(x => x.PriceId)
            .GreaterThan(0).WithMessage("Invalid price selection");

        RuleFor(x => x.StartTime)
            .NotEmpty().WithMessage("Start time is required")
            .GreaterThan(DateTime.Now).WithMessage("Start time must be in the future");

        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("End time is required")
            .GreaterThan(x => x.StartTime).WithMessage("End time must be after start time");

        RuleFor(x => x.NumberOfPeople)
            .GreaterThan(0).WithMessage("Number of people must be greater than 0");
    }
}

