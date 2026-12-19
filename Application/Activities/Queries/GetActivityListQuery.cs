using Application.Activities.DTOs;
using MediatR;

namespace Application.Activities.Queries;

// Query: reads data, changes nothing. It carries no data, and its response is a list of activities.
public class GetActivityListQuery : IRequest<List<ActivityDTO>> { }
