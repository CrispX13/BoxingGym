using BoxingGym.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace BoxingGym.Api.Infrastructure.Services;

public class VisitService
{
    private readonly AppDbContext _db;

    public VisitService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Visit> RegisterVisitAsync(
        Guid clientId,
        Guid? coachId,
        Guid? trainingGroupId,
        DateTime? visitDateTime = null,
        CancellationToken ct = default)
    {
        var client = await _db.Clients.FindAsync(new object[] { clientId }, ct);
        if (client == null)
            throw new InvalidOperationException("Client not found");

        var now = visitDateTime ?? DateTime.UtcNow;

        // Ищем активный абонемент на момент визита
        var membership = await _db.ClientMemberships
            .Include(cm => cm.MembershipType)
            .Where(cm => cm.ClientId == clientId
                         && cm.StartDate <= now
                         && cm.EndDate > now)
            .OrderByDescending(cm => cm.StartDate)
            .FirstOrDefaultAsync(ct);

        if (membership == null)
            throw new InvalidOperationException("No active membership for this date");

        var type = membership.MembershipType;

        // Если есть лимит посещений
        if (type.MonthlyVisitLimit.HasValue)
        {
            if (!membership.TotalVisitsAllowed.HasValue)
                throw new InvalidOperationException("Membership is misconfigured");

            if (membership.UsedVisits >= membership.TotalVisitsAllowed.Value)
                throw new InvalidOperationException("Membership visits limit reached");
        }

        var visit = new Visit
        {
            Id = Guid.NewGuid(),
            ClientId = clientId,
            ClientMembershipId = membership.Id,
            CoachId = coachId,
            TrainingGroupId = trainingGroupId,
            VisitDateTime = now
        };

        _db.Visits.Add(visit);

        // Счётчик использованных посещений увеличиваем только для лимитных абонементов
        if (type.MonthlyVisitLimit.HasValue)
        {
            membership.UsedVisits += 1;
        }

        await _db.SaveChangesAsync(ct);

        return visit;
    }
}
