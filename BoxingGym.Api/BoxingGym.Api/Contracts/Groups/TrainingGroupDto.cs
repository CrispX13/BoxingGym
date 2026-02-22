namespace BoxingGym.Api.Contracts.Groups;

public class TrainingGroupDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public Guid CoachId { get; set; }
    public string CoachName { get; set; } = null!;
    public int Capacity { get; set; }
    public string? ScheduleDescription { get; set; }
}
