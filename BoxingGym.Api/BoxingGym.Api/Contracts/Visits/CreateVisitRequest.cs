namespace BoxingGym.Api.Contracts.Visits;

public class CreateVisitRequest
{
    public Guid ClientId { get; set; }
    public Guid? CoachId { get; set; }
    public Guid? TrainingGroupId { get; set; }

    // если не передать, возьмём текущее время на сервере
    public DateTime? VisitDateTime { get; set; }
}
