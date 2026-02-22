using BoxingGym.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace BoxingGym.Api.Infrastructure.Services;

public class MembershipService
{
    private readonly AppDbContext _db;

    public MembershipService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ClientMembership> IssueMembershipAsync(Guid clientId, int membershipTypeId, DateTime month, CancellationToken ct = default)
    {
        var client = await _db.Clients.FindAsync(new object[] { clientId }, ct);
        if (client == null)
            throw new InvalidOperationException("Client not found");

        var type = await _db.MembershipTypes.FindAsync(new object[] { membershipTypeId }, ct);
        if (type == null)
            throw new InvalidOperationException("Membership type not found");

        // нормализуем месяц (первое число месяца)
        var normalizedMonth = new DateTime(month.Year, month.Month, 1);

        var startDate = new DateTime(month.Year, month.Month, 5);
        var nextMonth = month.AddMonths(1);
        var endDate = new DateTime(nextMonth.Year, nextMonth.Month, 5);

        // Находим предыдущий абонемент (за прошлый месяц) для переноса
        var previousMonth = normalizedMonth.AddMonths(-1);

        var previousMembership = await _db.ClientMemberships
            .Where(cm => cm.ClientId == clientId && cm.Month == previousMonth)
            .FirstOrDefaultAsync(ct);

        int? carriedOver = null;

        if (type.MonthlyVisitLimit.HasValue)
        {
            // только для абонементов с лимитом
            if (previousMembership != null && previousMembership.TotalVisitsAllowed.HasValue)
            {
                var remaining = previousMembership.TotalVisitsAllowed.Value - previousMembership.UsedVisits;
                if (remaining > 0)
                    carriedOver = remaining;
            }
        }

        int? initialVisits = type.MonthlyVisitLimit;
        int? totalVisits = null;

        if (type.MonthlyVisitLimit.HasValue)
        {
            totalVisits = (initialVisits ?? 0) + (carriedOver ?? 0);
        }

        var membership = new ClientMembership
        {
            Id = Guid.NewGuid(),
            ClientId = clientId,
            MembershipTypeId = membershipTypeId,
            Month = normalizedMonth,
            StartDate = startDate,
            EndDate = endDate,
            InitialVisits = initialVisits,
            CarriedOverVisits = carriedOver,
            TotalVisitsAllowed = totalVisits,
            UsedVisits = 0
        };

        _db.ClientMemberships.Add(membership);
        await _db.SaveChangesAsync(ct);

        return membership;
    }
}
