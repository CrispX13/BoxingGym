using System.ComponentModel;

namespace BoxingGym.Api.Domain;

public class ClientMembership
{
    public Guid Id { get; set; }

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public int MembershipTypeId { get; set; }
    public MembershipType MembershipType { get; set; } = null!;

    // Месяц, за который абонемент (например, 2026-03-01)
    public DateTime Month { get; set; }

    public DateTime StartDate { get; set; } // обычно 5 число
    public DateTime EndDate { get; set; }   // 5 след. месяца

    public int? InitialVisits { get; set; }       // исходный лимит
    public int? CarriedOverVisits { get; set; }   // перетекшие
    public int? TotalVisitsAllowed { get; set; }  // Initial + CarriedOver

    public int UsedVisits { get; set; }

    public ICollection<Visit> Visits { get; set; } = new List<Visit>();
}
