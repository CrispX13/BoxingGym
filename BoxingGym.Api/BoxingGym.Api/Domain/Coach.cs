namespace BoxingGym.Api.Domain;

public class Coach
{

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public Guid Id { get; set; }

    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Notes { get; set; }

    public ICollection<TrainingGroup> Groups { get; set; } = new List<TrainingGroup>();
}
