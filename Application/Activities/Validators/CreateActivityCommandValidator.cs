using Application.Activities.Commands;
using Application.Activities.DTOs;
using FluentValidation;

namespace Application.Activities.Validators;

// Runs automatically before CreateActivityCommandHandler (see ValidationBehavior).
public class CreateActivityCommandValidator
    : BaseActivityValidator<CreateActivityCommand, CreateActivityDTO>
{
    public CreateActivityCommandValidator() : base(x => x.ActivityDto)
    {
        // Only for new activities: editing an activity that has already happened is still allowed.
        RuleFor(x => x.ActivityDto.Date)
            .GreaterThan(DateTime.Now).WithMessage("Date must be in the future")
            .OverridePropertyName("Date");
    }
}
