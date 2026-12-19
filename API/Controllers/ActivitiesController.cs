using Application.Activities.Commands;
using Application.Activities.DTOs;
using Application.Activities.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

// The controller only handles HTTP. Each action sends a request to MediatR,
// which runs the matching handler in the Application project.
// It only ever sees DTOs, never the Domain entity.
public class ActivitiesController(IMediator mediator) : BaseApiController
{
    // curl.exe --ssl-no-revoke https://localhost:5001/api/activities
    [HttpGet]
    public async Task<ActionResult<List<ActivityDTO>>> GetActivities(CancellationToken cancellationToken)
    {
        return await mediator.Send(new GetActivityListQuery(), cancellationToken);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ActivityDTO>> GetActivityDetail(string id, CancellationToken cancellationToken)
    {
        var activity = await mediator.Send(new GetActivityDetailsQuery { Id = id }, cancellationToken);
        if (activity is null) return NotFound();

        return activity;
    }

    [HttpPost]
    public async Task<ActionResult<string>> CreateActivity(CreateActivityDTO activityDto, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(new CreateActivityCommand { ActivityDto = activityDto }, cancellationToken);

        // 201 Created, with a Location header pointing at the new activity.
        return CreatedAtAction(nameof(GetActivityDetail), new { id }, id);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> EditActivity(string id, EditActivityDTO activityDto, CancellationToken cancellationToken)
    {
        // The URL decides which activity is edited, whatever Id is in the body.
        activityDto.Id = id;

        var found = await mediator.Send(new EditActivityCommand { ActivityDto = activityDto }, cancellationToken);
        if (!found) return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteActivity(string id, CancellationToken cancellationToken)
    {
        var found = await mediator.Send(new DeleteActivityCommand { Id = id }, cancellationToken);
        if (!found) return NotFound();

        return NoContent();
    }
}
