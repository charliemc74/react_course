using MediatR;
using Persistence;

namespace Application.Activities.Commands;

public class DeleteActivityCommandHandler(AppDbContext context)
    : IRequestHandler<DeleteActivityCommand, bool>
{
    public async Task<bool> Handle(DeleteActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = await context.Activities.FindAsync([request.Id], cancellationToken);
        if (activity is null) return false;

        context.Activities.Remove(activity);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
