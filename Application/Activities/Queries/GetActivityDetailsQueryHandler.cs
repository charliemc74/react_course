using Application.Activities.DTOs;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Activities.Queries;

public class GetActivityDetailsQueryHandler(AppDbContext context, IMapper mapper)
    : IRequestHandler<GetActivityDetailsQuery, ActivityDTO?>
{
    public async Task<ActivityDTO?> Handle(GetActivityDetailsQuery request, CancellationToken cancellationToken)
    {
        return await context.Activities
            .Where(a => a.Id == request.Id)
            .ProjectTo<ActivityDTO>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
