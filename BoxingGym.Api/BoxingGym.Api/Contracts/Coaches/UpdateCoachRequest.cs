namespace BoxingGym.Api.Contracts.Coaches;

public class UpdateCoachRequest
{
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Notes { get; set; }
}
