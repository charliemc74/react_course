namespace Application.Activities.DTOs;

// What the API sends back when reading activities. Decoupled from the Domain entity,
// so the database model can change without changing what clients receive.
public class ActivityDTO
{
    public required string Id { get; set; }
    public required string Title { get; set; }
    public DateTime Date { get; set; }
    public required string Description { get; set; }
    public required string Category { get; set; }
    public bool IsCancelled { get; set; }
    public required string City { get; set; }
    public required string Venue { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}
