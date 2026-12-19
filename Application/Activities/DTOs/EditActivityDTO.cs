namespace Application.Activities.DTOs;

// What a client sends to edit an activity: everything Create has, plus the Id and IsCancelled.
// The controller sets Id from the URL, so a client can't edit a different activity by changing the body.
public class EditActivityDTO : CreateActivityDTO
{
    public string Id { get; set; } = string.Empty;
    public bool IsCancelled { get; set; }
}
