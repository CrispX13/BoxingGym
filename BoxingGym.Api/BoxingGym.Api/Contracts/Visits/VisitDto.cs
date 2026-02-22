namespace BoxingGym.Api.Contracts.Visits;

public class VisitDto
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid ClientMembershipId { get; set; }
    public Guid? CoachId { get; set; }
    public Guid? TrainingGroupId { get; set; }
    public DateTime VisitDateTime { get; set; }
}
