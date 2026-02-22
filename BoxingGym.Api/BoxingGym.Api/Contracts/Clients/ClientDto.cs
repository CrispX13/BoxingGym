namespace BoxingGym.Api.Contracts.Clients;

public class ClientDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Source { get; set; }
    public int Status { get; set; }
    public string? Notes { get; set; }
}
