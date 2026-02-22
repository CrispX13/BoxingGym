using System.ComponentModel;

namespace BoxingGym.Api.Domain;

public class TrainingGroup
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public Guid CoachId { get; set; }
    public Coach Coach { get; set; } = null!;

    public int Capacity { get; set; }

    public string? ScheduleDescription { get; set; } // пока строкой: "Пн/Ср/Пт 19:00"

    public ICollection<Visit> Visits { get; set; } = new List<Visit>();
}
