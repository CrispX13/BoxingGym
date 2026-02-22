namespace BoxingGym.Api.Contracts.Coaches;

public class CoachDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Notes { get; set; }
}
