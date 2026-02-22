namespace BoxingGym.Api.Contracts.Clients;

public class CreateClientRequest
{
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Source { get; set; }
    public int Status { get; set; } = 1; // Active
    public string? Notes { get; set; }
}
