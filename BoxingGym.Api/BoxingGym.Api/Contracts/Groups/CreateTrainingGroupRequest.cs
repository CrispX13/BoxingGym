namespace BoxingGym.Api.Contracts.Groups;

public class CreateTrainingGroupRequest
{
    public string Name { get; set; } = null!;
    public Guid CoachId { get; set; }
    public int Capacity { get; set; }
    public string? ScheduleDescription { get; set; }
}
