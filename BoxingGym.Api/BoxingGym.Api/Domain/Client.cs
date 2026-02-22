using System.ComponentModel;

namespace BoxingGym.Api.Domain;

public enum ClientStatus
{
    Active = 1,
    Frozen = 2,
    Left = 3
}

public class Client
{
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public Guid Id { get; set; }

    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateTime? BirthDate { get; set; }

    public string? Source { get; set; } // откуда пришёл
    public ClientStatus Status { get; set; } = ClientStatus.Active;

    public string? Notes { get; set; }

    // Навигационные свойства (позже)
    public ICollection<ClientMembership> Memberships { get; set; } = new List<ClientMembership>();
    public ICollection<Visit> Visits { get; set; } = new List<Visit>();
}
