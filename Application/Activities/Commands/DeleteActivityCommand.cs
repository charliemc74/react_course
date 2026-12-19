using MediatR;

namespace Application.Activities.Commands;

// Returns false when there is no activity with this Id, so the controller can send a 404.
public class DeleteActivityCommand : IRequest<bool>
{
    public required string Id { get; set; }
}
