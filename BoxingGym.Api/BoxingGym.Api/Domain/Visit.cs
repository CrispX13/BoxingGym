namespace BoxingGym.Api.Domain;

public class Visit
{
    public Guid Id { get; set; }

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public Guid ClientMembershipId { get; set; }
    public ClientMembership ClientMembership { get; set; } = null!;

    public Guid? CoachId { get; set; }
    public Coach? Coach { get; set; }

    public Guid? TrainingGroupId { get; set; }
    public TrainingGroup? TrainingGroup { get; set; }

    public DateTime VisitDateTime { get; set; }
}
