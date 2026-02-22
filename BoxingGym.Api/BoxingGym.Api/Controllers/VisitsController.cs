using BoxingGym.Api.Contracts.Visits;
using BoxingGym.Api.Infrastructure;
using BoxingGym.Api.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoxingGym.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisitsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly VisitService _visitService;

    public VisitsController(AppDbContext db, VisitService visitService)
    {
        _db = db;
        _visitService = visitService;
    }

    // POST: api/visits
    [HttpPost]
    public async Task<ActionResult<VisitDto>> CreateVisit(CreateVisitRequest request, CancellationToken ct)
    {
        try
        {
            var visit = await _visitService.RegisterVisitAsync(
                request.ClientId,
                request.CoachId,
                request.TrainingGroupId,
                request.VisitDateTime,
                ct);

            var dto = new VisitDto
            {
                Id = visit.Id,
                ClientId = visit.ClientId,
                ClientMembershipId = visit.ClientMembershipId,
                CoachId = visit.CoachId,
                TrainingGroupId = visit.TrainingGroupId,
                VisitDateTime = visit.VisitDateTime
            };

            return Ok(dto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // GET: api/visits/by-client/{clientId}
    [HttpGet("by-client/{clientId:guid}")]
    public async Task<ActionResult<IEnumerable<VisitDto>>> GetClientVisits(Guid clientId)
    {
        var visits = await _db.Visits
            .AsNoTracking()
            .Where(v => v.ClientId == clientId)
            .OrderByDescending(v => v.VisitDateTime)
            .Select(v => new VisitDto
            {
                Id = v.Id,
                ClientId = v.ClientId,
                ClientMembershipId = v.ClientMembershipId,
                CoachId = v.CoachId,
                TrainingGroupId = v.TrainingGroupId,
                VisitDateTime = v.VisitDateTime
            })
            .ToListAsync();

        return Ok(visits);
    }
}
