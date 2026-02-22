using BoxingGym.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoxingGym.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/dashboard/summary?from=2026-03-01&to=2026-03-31
    [HttpGet("summary")]
    public async Task<ActionResult<object>> GetSummary([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var now = DateTime.UtcNow;

        // Активные клиенты (у кого есть активный абонемент)
        var activeClientsCount = await _db.ClientMemberships
            .Where(cm => cm.StartDate <= now && cm.EndDate > now)
            .Select(cm => cm.ClientId)
            .Distinct()
            .CountAsync();

        // Период для посещений
        var fromDate = from ?? now.Date;
        var toDate = to ?? now.Date.AddDays(1);

        var visitsCount = await _db.Visits
            .Where(v => v.VisitDateTime >= fromDate && v.VisitDateTime < toDate)
            .CountAsync();

        // Клиенты, давно не ходившие (30+ дней)
        var threshold = now.AddDays(-30);

        var staleClients = await _db.Clients
            .Select(c => new
            {
                c.Id,
                c.FullName,
                LastVisit = _db.Visits
                    .Where(v => v.ClientId == c.Id)
                    .OrderByDescending(v => v.VisitDateTime)
                    .Select(v => (DateTime?)v.VisitDateTime)
                    .FirstOrDefault()
            })
            .Where(x => x.LastVisit == null || x.LastVisit < threshold)
            .ToListAsync();

        return Ok(new
        {
            ActiveClientsCount = activeClientsCount,
            VisitsCount = visitsCount,
            StaleClients = staleClients
        });
    }
}
