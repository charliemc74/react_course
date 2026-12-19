using Application.Activities.DTOs;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Activities.Queries;

// MediatR links this handler to GetActivityListQuery through the IRequestHandler interface.
public class GetActivityListQueryHandler(AppDbContext context, IMapper mapper)
    : IRequestHandler<GetActivityListQuery, List<ActivityDTO>>
{
    public async Task<List<ActivityDTO>> Handle(GetActivityListQuery request, CancellationToken cancellationToken)
    {
        // ProjectTo turns the mapping into the SQL SELECT, so only the DTO's columns are read.
        return await context.Activities
            .ProjectTo<ActivityDTO>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
