namespace Application.Activities.DTOs;

// What a client sends to create an activity. No Id (the server generates it)
// and no IsCancelled (a new activity is never cancelled).
public class CreateActivityDTO
{
    public required string Title { get; set; }
    public DateTime Date { get; set; }
    public required string Description { get; set; }
    public required string Category { get; set; }
    public required string City { get; set; }
    public required string Venue { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}
