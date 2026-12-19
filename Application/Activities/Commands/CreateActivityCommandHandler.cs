using AutoMapper;
using Domain;
using MediatR;
using Persistence;

namespace Application.Activities.Commands;

public class CreateActivityCommandHandler(AppDbContext context, IMapper mapper)
    : IRequestHandler<CreateActivityCommand, string>
{
    public async Task<string> Handle(CreateActivityCommand request, CancellationToken cancellationToken)
    {
        // Build a new entity from the DTO. Activity generates its own Id.
        var activity = mapper.Map<Activity>(request.ActivityDto);

        context.Activities.Add(activity);
        await context.SaveChangesAsync(cancellationToken);

        return activity.Id;
    }
}
