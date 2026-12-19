using Application.Activities.DTOs;
using AutoMapper;
using Domain;

namespace Application.Core;

// AutoMapper finds this class when it scans the Application project.
// Each CreateMap<Source, Destination>() says "these two types can be mapped", matching properties by name.
public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        // Reading: entity -> what the API returns (GET list and GET details).
        CreateMap<Activity, ActivityDTO>();

        // Writing: what the client sends -> entity (POST and PUT).
        CreateMap<CreateActivityDTO, Activity>();
        CreateMap<EditActivityDTO, Activity>();
    }
}
