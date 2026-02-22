namespace BoxingGym.Api.Contracts.Auth;

public class RegisterClientRequest
{
    public string UserName { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Email { get; set; }
}
