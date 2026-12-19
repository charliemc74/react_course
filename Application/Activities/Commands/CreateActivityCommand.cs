using Application.Activities.DTOs;
using MediatR;

namespace Application.Activities.Commands;

// Command: changes data. Returns the new activity's Id.
public class CreateActivityCommand : IRequest<string>
{
    public required CreateActivityDTO ActivityDto { get; set; }
}
