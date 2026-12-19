using Application.Activities.DTOs;
using FluentValidation;

namespace Application.Activities.Validators;

// Rules shared by create and edit. EditActivityDTO inherits from CreateActivityDTO,
// so both commands can reuse these rules. The selector says where the DTO is inside the command.
public class BaseActivityValidator<TCommand, TDto> : AbstractValidator<TCommand>
    where TDto : CreateActivityDTO
{
    public BaseActivityValidator(Func<TCommand, TDto> selector)
    {
        // NotEmpty also rejects strings that are only spaces.
        RuleFor(x => selector(x).Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(100).WithMessage("Title must not exceed 100 characters")
            .OverridePropertyName("Title");

        RuleFor(x => selector(x).Description)
            .NotEmpty().WithMessage("Description is required")
            .OverridePropertyName("Description");

        RuleFor(x => selector(x).Category)
            .NotEmpty().WithMessage("Category is required")
            .OverridePropertyName("Category");

        RuleFor(x => selector(x).City)
            .NotEmpty().WithMessage("City is required")
            .OverridePropertyName("City");

        RuleFor(x => selector(x).Venue)
            .NotEmpty().WithMessage("Venue is required")
            .OverridePropertyName("Venue");

        // Coordinates are optional, but must be real positions when they're given.
        RuleFor(x => selector(x).Latitude)
            .InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90")
            .When(x => selector(x).Latitude.HasValue)
            .OverridePropertyName("Latitude");

        RuleFor(x => selector(x).Longitude)
            .InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180")
            .When(x => selector(x).Longitude.HasValue)
            .OverridePropertyName("Longitude");
    }
}
