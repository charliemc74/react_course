using AutoMapper;
using MediatR;
using Persistence;

namespace Application.Activities.Commands;

public class EditActivityCommandHandler(AppDbContext context, IMapper mapper)
    : IRequestHandler<EditActivityCommand, bool>
{
    public async Task<bool> Handle(EditActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = await context.Activities.FindAsync([request.ActivityDto.Id], cancellationToken);
        if (activity is null) return false;

        // Copy the DTO's values onto the tracked entity (source, destination).
        // EF then works out which columns changed.
        mapper.Map(request.ActivityDto, activity);

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
