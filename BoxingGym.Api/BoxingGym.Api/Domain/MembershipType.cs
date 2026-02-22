namespace BoxingGym.Api.Domain;

public class MembershipType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    public decimal Price { get; set; }

    // Лимит посещений в месяц, null для безлимита
    public int? MonthlyVisitLimit { get; set; }

    public ICollection<ClientMembership> ClientMemberships { get; set; } = new List<ClientMembership>();
}
