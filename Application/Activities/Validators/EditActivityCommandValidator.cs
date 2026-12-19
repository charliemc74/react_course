using Application.Activities.Commands;
using Application.Activities.DTOs;
using FluentValidation;

namespace Application.Activities.Validators;

// Runs automatically before EditActivityCommandHandler (see ValidationBehavior).
public class EditActivityCommandValidator
    : BaseActivityValidator<EditActivityCommand, EditActivityDTO>
{
    public EditActivityCommandValidator() : base(x => x.ActivityDto)
    {
        RuleFor(x => x.ActivityDto.Id)
            .NotEmpty().WithMessage("Id is required")
            .OverridePropertyName("Id");
    }
}
