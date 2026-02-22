namespace BoxingGym.Api.Contracts.Memberships;

public class IssueMembershipRequest
{
    public Guid ClientId { get; set; }
    public int MembershipTypeId { get; set; }

    // Месяц, за который абонемент (например, 2026-03-01, день игнорируем)
    public DateTime Month { get; set; }
}
