using Application.Activities.DTOs;
using MediatR;

namespace Application.Activities.Queries;

// Returns null when there is no activity with this Id, so the controller can send a 404.
public class GetActivityDetailsQuery : IRequest<ActivityDTO?>
{
    public required string Id { get; set; }
}
