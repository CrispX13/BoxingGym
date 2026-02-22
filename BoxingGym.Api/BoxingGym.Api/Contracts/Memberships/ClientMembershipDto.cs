namespace BoxingGym.Api.Contracts.Memberships;

public class ClientMembershipDto
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public int MembershipTypeId { get; set; }
    public string MembershipTypeName { get; set; } = null!;
    public DateTime Month { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? InitialVisits { get; set; }
    public int? CarriedOverVisits { get; set; }
    public int? TotalVisitsAllowed { get; set; }
    public int UsedVisits { get; set; }
}
