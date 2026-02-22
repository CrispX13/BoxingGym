using BoxingGym.Api.Contracts.Coaches;
using BoxingGym.Api.Domain;
using BoxingGym.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoxingGym.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoachesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CoachesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CoachDto>>> GetCoaches()
    {
        var coaches = await _db.Coaches
            .AsNoTracking()
            .OrderBy(c => c.FullName)
            .Select(c => new CoachDto
            {
                Id = c.Id,
                FullName = c.FullName,
                Phone = c.Phone,
                Notes = c.Notes
            })
            .ToListAsync();

        return Ok(coaches);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CoachDto>> GetCoach(Guid id)
    {
        var coach = await _db.Coaches
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CoachDto
            {
                Id = c.Id,
                FullName = c.FullName,
                Phone = c.Phone,
                Notes = c.Notes
            })
            .FirstOrDefaultAsync();

        if (coach == null)
            return NotFound();

        return Ok(coach);
    }

    [HttpPost]
    public async Task<ActionResult<CoachDto>> CreateCoach(CreateCoachRequest request)
    {
        var coach = new Coach
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Phone = request.Phone,
            Notes = request.Notes
        };

        _db.Coaches.Add(coach);
        await _db.SaveChangesAsync();

        var dto = new CoachDto
        {
            Id = coach.Id,
            FullName = coach.FullName,
            Phone = coach.Phone,
            Notes = coach.Notes
        };

        return CreatedAtAction(nameof(GetCoach), new { id = coach.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateCoach(Guid id, UpdateCoachRequest request)
    {
        var coach = await _db.Coaches.FindAsync(id);
        if (coach == null)
            return NotFound();

        coach.FullName = request.FullName;
        coach.Phone = request.Phone;
        coach.Notes = request.Notes;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteCoach(Guid id)
    {
        var coach = await _db.Coaches.FindAsync(id);
        if (coach == null)
            return NotFound();

        _db.Coaches.Remove(coach);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
